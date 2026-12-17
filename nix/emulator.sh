#!/usr/bin/env bash
# Boots the MCalc Android emulator and prints its adb serial on stdout.
#
#   nix run .#emulator              start it (or reuse a running one)
#   nix run .#emulator -- --wipe    start it from a factory reset
#   nix run .#emulator -- stop      shut it down
#
# The AVD is created on first use under $XDG_DATA_HOME/mcalc/avd. Everything
# but the serial goes to stderr, so `serial="$(nix run .#emulator)"` works.
#
# Environment:
#   MCALC_EMULATOR_WINDOW=1     show a window (default: headless)
#   MCALC_EMULATOR_GPU=host     GPU mode (default: swiftshader_indirect)
#   MCALC_EMULATOR_PORT=5580    console port; the serial is emulator-<port>
#   MCALC_EMULATOR_BOOT_TIMEOUT boot timeout in seconds (default: 300)
set -euo pipefail

: "${ANDROID_SDK_ROOT:?run this through 'nix run .#emulator'}"

AVD_NAME="mcalc"
# AOSP image without Google APIs; android-nixpkgs has none newer than API 36.
SYSTEM_IMAGE="system-images;android-36;default;x86_64"
DEVICE_PROFILE="pixel_7"
PORT="${MCALC_EMULATOR_PORT:-5580}"
SERIAL="emulator-$PORT"
GPU="${MCALC_EMULATOR_GPU:-swiftshader_indirect}"
BOOT_TIMEOUT="${MCALC_EMULATOR_BOOT_TIMEOUT:-300}"

STATE_DIR="${XDG_DATA_HOME:-$HOME/.local/share}/mcalc"
export ANDROID_AVD_HOME="$STATE_DIR/avd"
LOG_FILE="$STATE_DIR/emulator.log"

log() {
    echo "emulator: $*" >&2
}

die() {
    log "error: $*"
    exit 1
}

is_listed() {
    adb devices | grep -q "^${SERIAL}[[:space:]]"
}

is_running() {
    adb devices | grep -q "^${SERIAL}[[:space:]]*device$"
}

create_avd() {
    local config="$ANDROID_AVD_HOME/$AVD_NAME.avd/config.ini"
    local sysdir
    sysdir="$(echo "$SYSTEM_IMAGE" | tr ';' '/')/"

    if [ -f "$ANDROID_AVD_HOME/$AVD_NAME.ini" ]; then
        grep -qxF "image.sysdir.1=$sysdir" "$config" 2>/dev/null && return 0
        log "the AVD uses another system image; recreating it"
    fi

    log "creating AVD '$AVD_NAME' ($SYSTEM_IMAGE)"
    mkdir -p "$ANDROID_AVD_HOME"
    echo no | avdmanager --silent create avd \
        --name "$AVD_NAME" \
        --package "$SYSTEM_IMAGE" \
        --device "$DEVICE_PROFILE" \
        --force >&2

    # A hardware keyboard lets `adb shell input text` and a real keyboard type.
    sed -i '/^hw.keyboard=/d' "$config"
    echo "hw.keyboard=yes" >>"$config"
}

wait_for_boot() {
    local emulator_pid="$1"
    local waited=0

    log "waiting for $SERIAL to boot (log: $LOG_FILE)"
    while [ "$(adb -s "$SERIAL" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" != "1" ]; do
        if [ "$emulator_pid" != "" ] && ! kill -0 "$emulator_pid" 2>/dev/null; then
            tail -n 20 "$LOG_FILE" >&2 || true
            die "the emulator exited during boot"
        fi
        if [ "$waited" -ge "$BOOT_TIMEOUT" ]; then
            die "$SERIAL did not boot within ${BOOT_TIMEOUT}s"
        fi
        sleep 2
        waited=$((waited + 2))
    done

    # Animations make UI checks slow.
    for setting in window_animation_scale transition_animation_scale animator_duration_scale; do
        adb -s "$SERIAL" shell settings put global "$setting" 0
    done
    adb -s "$SERIAL" shell input keyevent KEYCODE_WAKEUP
    adb -s "$SERIAL" shell wm dismiss-keyguard >/dev/null 2>&1 || true
}

start() {
    local wipe=()
    for arg in "$@"; do
        case "$arg" in
        --wipe) wipe=(-wipe-data) ;;
        *) die "unknown option: $arg" ;;
        esac
    done

    [ -r /dev/kvm ] && [ -w /dev/kvm ] || die "/dev/kvm is not accessible; the x86_64 image needs KVM"

    adb start-server >/dev/null 2>&1

    if is_running; then
        if [ "${#wipe[@]}" -gt 0 ]; then
            die "$SERIAL is already running; stop it first to wipe it"
        fi
        wait_for_boot ""
        log "$SERIAL is already running"
        echo "$SERIAL"
        return 0
    fi

    is_listed && die "$SERIAL is offline; stop it with 'nix run .#emulator -- stop'"

    create_avd

    local window=()
    if [ "${MCALC_EMULATOR_WINDOW:-0}" != "1" ] || { [ "${DISPLAY:-}" = "" ] && [ "${WAYLAND_DISPLAY:-}" = "" ]; }; then
        window=(-no-window)
    fi

    mkdir -p "$STATE_DIR"
    log "starting $AVD_NAME on $SERIAL"
    nohup emulator \
        -avd "$AVD_NAME" \
        -port "$PORT" \
        -gpu "$GPU" \
        -no-audio \
        -no-boot-anim \
        "${window[@]}" \
        "${wipe[@]}" \
        >"$LOG_FILE" 2>&1 </dev/null &
    local emulator_pid=$!
    disown "$emulator_pid"

    wait_for_boot "$emulator_pid"
    log "$SERIAL is ready"
    echo "$SERIAL"
}

stop() {
    if ! is_listed; then
        log "$SERIAL is not running"
        return 0
    fi
    adb -s "$SERIAL" emu kill >&2 || true

    local waited=0
    while is_listed; do
        if [ "$waited" -ge 30 ]; then
            die "$SERIAL did not shut down within 30s"
        fi
        sleep 1
        waited=$((waited + 1))
    done
    log "stopped $SERIAL"
}

case "${1:-start}" in
start)
    shift || true
    start "$@"
    ;;
stop) stop ;;
--*) start "$@" ;;
*) die "unknown command: $1 (use start or stop)" ;;
esac
