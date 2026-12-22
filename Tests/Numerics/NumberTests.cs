using System.Globalization;
using System.Numerics;
using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Tests.Numerics;

[TestFixture]
public class NumberTests
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static Number Decimal(decimal value) =>
        Number.Parse(value.ToString(Invariant), Invariant);

    private static void AtPrecision(int precision, Action action)
    {
        var previous = Number.Precision;

        try
        {
            Number.Precision = precision;
            action();
        }
        finally
        {
            Number.Precision = previous;
        }
    }

    private static string Text(Number value) =>
        value.ToString("G", Invariant);

    private static Number Value(Result<Number> result)
    {
        var value = result.Value as Number?;

        Assert.That(value, Is.Not.Null, "Expected a value");

        return value!.Value;
    }

    [Test]
    public void EqualityUsesPrecisionWhileRetainingWorkingDigits()
    {
        AtPrecision(3, () =>
        {
            var third = Value(Number.One.DivideWith(Number.CreateUnsafe(3)));
            var rounded = Number.Parse("0.333", Invariant);

            Number.Precision = 8;
            Assert.That(third, Is.Not.EqualTo(rounded));

            Number.Precision = 3;
            Assert.That(third, Is.EqualTo(rounded));
            Assert.That(third.CompareTo(rounded), Is.Zero);
            Assert.That(third.GetHashCode(), Is.EqualTo(rounded.GetHashCode()));
        });
    }

    private static Error Error(Result<Number> result)
    {
        var error = result.Value as Error;

        Assert.That(error, Is.Not.Null, "Expected an error");

        return error!;
    }

    [Test]
    public void PrecisionControlsTheNumberOfDecimalPlaces() => AtPrecision(3, () =>
    {
        Assert.That(Text(Value(Number.One.DivideWith(Number.CreateUnsafe(3)))),
            Is.EqualTo("0.333"));

        AtPrecision(2, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Value(Number.One.DivideWith(Number.CreateUnsafe(3)))),
                    Is.EqualTo("0.33"));
                Assert.That(Text(Value(Number.CreateUnsafe(2).DivideWith(Number.CreateUnsafe(3)))),
                    Is.EqualTo("0.67"));
            }
        });
    });

    [Test]
    public void DecimalArithmeticIsExact() => AtPrecision(3, () =>
    {
        var sum = Value(Decimal(0.1m).AddTo(Decimal(0.2m)));
        var product = Value(Decimal(0.1m).MultiplyWith(Decimal(0.2m)));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(sum), Is.EqualTo("0.3"));
            Assert.That(Text(product), Is.EqualTo("0.02"));
        }
    });

    [Test]
    public void ArithmeticOperationsAreEvaluated() => AtPrecision(3, () =>
    {
        var left = Decimal(0.1m);
        var right = Decimal(0.2m);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Value(left.AddTo(right)), Is.EqualTo(Decimal(0.3m)));
            Assert.That(Value(right.SubtractFrom(left)), Is.EqualTo(Decimal(0.1m)));
            Assert.That(Value(left.MultiplyWith(right)), Is.EqualTo(Decimal(0.02m)));
            Assert.That(Value(right.DivideWith(left)), Is.EqualTo(Number.CreateUnsafe(2)));
        }
    });

    [Test]
    public void ArithmeticAboveTheWholeDigitLimitIsRejected() => AtPrecision(0, () =>
    {
        var max = Number.Parse(
            new string('9', Number.MaxWholeDigits), Invariant);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Error(max.AddTo(Number.One)),
                Is.TypeOf<NumberOverflow>());
            Assert.That(Error(max.MultiplyWith(Number.CreateUnsafe(2))),
                Is.TypeOf<NumberOverflow>());
        }
    });

    [Test]
    public void InvalidOperationsReturnErrors()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Error(Number.One.DivideWith(Number.Zero)),
                Is.TypeOf<ZeroDivision>());
            Assert.That(Error(Number.NegativeOne.Sqrt()),
                Is.TypeOf<NegativeSquareRoot>());
            Assert.That(Error(Number.Zero.Ln()),
                Is.TypeOf<LogarithmDomainError>());
            Assert.That(Error(Number.CreateUnsafe(-3).Factorial()),
                Is.TypeOf<FactorialDomainError>());
        }
    }

    [Test]
    public void HyperbolicFunctionsReturnTheirOwnDomainErrors()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Error(Number.Zero.Coth()),
                Is.TypeOf<CothDomainError>());
            Assert.That(Error(Number.Zero.Csch()),
                Is.TypeOf<CschDomainError>());
            Assert.That(Error(Number.One.Acoth()),
                Is.TypeOf<AcothDomainError>());
            Assert.That(Error(Number.Zero.Asech()),
                Is.TypeOf<AsechDomainError>());
            Assert.That(Error(Number.CreateUnsafe(2).Asech()),
                Is.TypeOf<AsechDomainError>());
            Assert.That(Error(Number.Zero.Acsch()),
                Is.TypeOf<AcschDomainError>());
        }
    }

    [Test]
    public void ParsingRoundsToTheConfiguredPrecision() => AtPrecision(4, () =>
        Assert.That(Text(Number.Parse("1.234567", Invariant)),
            Is.EqualTo("1.2346")));

    [Test]
    public void PrecisionIsClampedToTheMaximum()
    {
        var previous = Number.Precision;

        try
        {
            Number.Precision = Number.MaxPrecision + 100;

            Assert.That(Number.Precision, Is.EqualTo(Number.MaxPrecision));
        }
        finally
        {
            Number.Precision = previous;
        }
    }

    [Test]
    public void ConstantsAreCorrectAtMaximumPrecision() =>
        AtPrecision(Number.MaxPrecision, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.Pi), Is.EqualTo(
                    "3.14159265358979323846264338327950288419716939937511"));
                Assert.That(Text(Number.E), Is.EqualTo(
                    "2.71828182845904523536028747135266249775724709369996"));
            }
        });

    [Test]
    public void HighPrecisionConstantsAndSquareRootAreCorrect() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(Number.Pi),
                Is.EqualTo("3.14159265358979323846264338328"));
            Assert.That(Text(Number.E),
                Is.EqualTo("2.718281828459045235360287471353"));
            Assert.That(Text(Value(Number.CreateUnsafe(2).Sqrt())),
                Is.EqualTo("1.41421356237309504880168872421"));
        }
    });

    [Test]
    public void ConstantsExceedDoubleResolutionAtSeventeenDecimalPlaces() =>
        AtPrecision(17, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.Pi),
                    Is.EqualTo("3.14159265358979324"));
                Assert.That(Text(Number.E),
                    Is.EqualTo("2.71828182845904524"));
            }
        });

    [Test]
    public void HighPrecisionTranscendentalFunctionsAreCorrect() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(Value(Number.CreateUnsafe(2).Ln())),
                Is.EqualTo("0.693147180559945309417232121458"));
            Assert.That(Text(Number.One.Sin()),
                Is.EqualTo("0.84147098480789650665250232163"));
            Assert.That(Text(Number.One.Cos()),
                Is.EqualTo("0.540302305868139717400936607443"));
            Assert.That(Text(Number.One.Tan()),
                Is.EqualTo("1.557407724654902230506974807458"));
            Assert.That(Text(Number.One.Cot()),
                Is.EqualTo("0.642092615934330703006419986594"));
            Assert.That(Text(Number.One.Atan()),
                Is.EqualTo("0.78539816339744830961566084582"));
            Assert.That(Text(Value(Decimal(0.5m).Asin())),
                Is.EqualTo("0.523598775598298873077107230547"));
            Assert.That(Text(Number.One.Sinh()),
                Is.EqualTo("1.175201193643801456882381850596"));
            Assert.That(Text(Number.One.Tanh()),
                Is.EqualTo("0.761594155955764888119458282605"));
            Assert.That(Text(Value(Number.CreateUnsafe(2).Acosh())),
                Is.EqualTo("1.316957896924816708625046347308"));
        }
    });

    [Test]
    public void MaximumPrecisionRootsAndLogarithmsAreCorrect() =>
        AtPrecision(Number.MaxPrecision, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Value(Number.CreateUnsafe(2).Sqrt())), Is.EqualTo(
                    "1.41421356237309504880168872420969807856967187537695"));
                Assert.That(Text(Number.CreateUnsafe(2).Cbrt()), Is.EqualTo(
                    "1.25992104989487316476721060727822835057025146470151"));
                Assert.That(Text(Value(Number.CreateUnsafe(2).Ln())), Is.EqualTo(
                    "0.69314718055994530941723212145817656807550013436026"));
                Assert.That(Text(Value(Number.CreateUnsafe(2).Log())), Is.EqualTo(
                    "0.30102999566398119521373889472449302676818988146211"));
            }
        });

    [Test]
    public void MaximumPrecisionTrigonometricFunctionsAreCorrect() =>
        AtPrecision(Number.MaxPrecision, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.One.Sin()), Is.EqualTo(
                    "0.84147098480789650665250232163029899962256306079837"));
                Assert.That(Text(Number.One.Cos()), Is.EqualTo(
                    "0.54030230586813971740093660744297660373231042061792"));
                Assert.That(Text(Number.One.Tan()), Is.EqualTo(
                    "1.55740772465490223050697480745836017308725077238152"));
                Assert.That(Text(Number.One.Cot()), Is.EqualTo(
                    "0.64209261593433070300641998659426562023027811391817"));
                Assert.That(Text(Number.One.Sec()), Is.EqualTo(
                    "1.85081571768092561791175324139865019347039665509401"));
                Assert.That(Text(Number.One.Csc()), Is.EqualTo(
                    "1.18839510577812121626159945237455100352782983409796"));
                Assert.That(Text(Number.One.Atan()), Is.EqualTo(
                    "0.78539816339744830961566084581987572104929234984378"));
                Assert.That(Text(Value(Decimal(0.5m).Asin())), Is.EqualTo(
                    "0.52359877559829887307710723054658381403286156656252"));
                Assert.That(Text(Value(Decimal(0.5m).Acos())), Is.EqualTo(
                    "1.04719755119659774615421446109316762806572313312504"));
            }
        });

    [Test]
    public void MaximumPrecisionHyperbolicFunctionsAreCorrect() =>
        AtPrecision(Number.MaxPrecision, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.One.Sinh()), Is.EqualTo(
                    "1.1752011936438014568823818505956008151557179813341"));
                Assert.That(Text(Number.One.Cosh()), Is.EqualTo(
                    "1.54308063481524377847790562075706168260152911236586"));
                Assert.That(Text(Number.One.Tanh()), Is.EqualTo(
                    "0.76159415595576488811945828260479359041276859725794"));
                Assert.That(Text(Number.One.Asinh()), Is.EqualTo(
                    "0.88137358701954302523260932497979230902816032826164"));
                Assert.That(Text(Value(Number.CreateUnsafe(2).Acosh())), Is.EqualTo(
                    "1.31695789692481670862504634730796844402698197146752"));
                Assert.That(Text(Value(Decimal(0.5m).Atanh())), Is.EqualTo(
                    "0.54930614433405484569762261846126285232374527891137"));
            }
        });

    [Test]
    public void LargeAnglesAreReducedToMaximumPrecisionAccuracy() =>
        AtPrecision(Number.MaxPrecision, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.Parse("1E+5", Invariant).Sin()), Is.EqualTo(
                    "0.03574879797201650931647050069580882900904569257811"));
                Assert.That(Text(Number.Parse("1E+10", Invariant).Sin()), Is.EqualTo(
                    "-0.48750602508751069152779429434810604167644731692279"));
                Assert.That(Text(Number.Parse("1E+100", Invariant).Cos()), Is.EqualTo(
                    "-0.92808190507465534345619464377695592818318207643905"));
            }
        });

    [Test]
    public void SineOfAnAngleWithManyWholeDigitsIsReduced() => AtPrecision(10, () =>
    {
        var sine = Number.Parse("1E+100", Invariant).Sin();

        Assert.That(sine.Abs(), Is.LessThanOrEqualTo(Number.One));
    });

    [Test]
    public void HighPrecisionReciprocalTrigonometricFunctionsAreCorrect() =>
        AtPrecision(30, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Text(Number.One.Sec()),
                    Is.EqualTo("1.850815717680925617911753241399"));
                Assert.That(Text(Number.One.Csc()),
                    Is.EqualTo("1.188395105778121216261599452375"));
                Assert.That(Text(Value(Number.One.Coth())),
                    Is.EqualTo("1.313035285499331303636161246931"));
            }
        });

    [Test]
    public void CircularFunctionsAreOddForAnglesBeyondAQuarterTurn() =>
        AtPrecision(30, () =>
        {
            var angle = Value(Value(Number.CreateUnsafe(3).MultiplyWith(Number.Pi))
                .DivideWith(Number.CreateUnsafe(4)));
            var negativeAngle = angle.Negate();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(negativeAngle.Sin(),
                    Is.EqualTo(angle.Sin().Negate()));
                Assert.That(negativeAngle.Tan(),
                    Is.EqualTo(angle.Tan().Negate()));
                Assert.That(negativeAngle.Cot(),
                    Is.EqualTo(angle.Cot().Negate()));
            }
        });

    [Test]
    public void FactorialOfANonIntegerIsRejected() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Error(Decimal(-0.5m).Factorial()),
                Is.TypeOf<FactorialDomainError>());
            Assert.That(Error(Decimal(2.5m).Factorial()),
                Is.TypeOf<FactorialDomainError>());
        }
    });

    [Test]
    public void DoubleFallbackIsNotUsedWhenTheValueExceedsDoubleResolution() =>
        AtPrecision(16, () =>
        {
            var square = Number.CreateUnsafe(BigInteger.Parse("10000000000000001"));
            var root = Value(square.Sqrt());

            Assert.That(Text(root), Is.EqualTo("100000000.000000005"));
        });

    [Test]
    public void PowHandlesFractionsBetweenZeroAndOne() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(Value(Decimal(0.5m).PowWith(Number.CreateUnsafe(2)))),
                Is.EqualTo("0.25"));
            Assert.That(Text(Value(Decimal(0.9m).PowWith(Number.CreateUnsafe(10)))),
                Is.EqualTo("0.3486784401"));

            Assert.That(Value(Decimal(0.5m).PowWith(Number.CreateUnsafe(1000))),
                Is.EqualTo(Number.Zero));
        }
    });

    [Test]
    public void PowHandlesLargeIntegerExponents() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(Value(Decimal(1.5m).PowWith(Number.CreateUnsafe(32)))),
                Is.EqualTo("431439.883273989195004105567932128906"));
            Assert.That(Text(Value(Decimal(-1.5m).PowWith(Number.CreateUnsafe(33)))),
                Is.EqualTo("-647159.824910983792506158351898193359"));
        }
    });

    // The expected values were computed with 640 significant digits.
    [TestCase("0.3", "-7", "4572.47371")]
    [TestCase("0.03", "-5", "41152263.37449")]
    [TestCase("0.001", "-5", "1000000000000000")]
    [TestCase("1.1", "50", "117.39085")]
    [TestCase("1.001", "1000", "2.71692")]
    [TestCase("0.99999", "100000", "0.36788")]
    [TestCase("1000", "4.5", "31622776601683.79332")]
    [TestCase("1000", "10.5", "31622776601683793319988935444327.18534")]
    [TestCase("2", "-1000000", "0")]
    [TestCase("1.5", "2000.5", "18645058094965099431881798398639030878611957533964768373057368560346927839885092588304894374884581817649649404625072215728944037205883310663021217584912413663600668011923972661131452508595902261120283946251539057968411870532834755464720672868623608018936220845372570310195533123920406374592088136865460834682675693420399216340859354452484457767662275373.94129")]
    public void PowerIsAccurateAtLowPrecision(string value, string exponent,
        string expected) => AtPrecision(5, () =>
        Assert.That(Text(Value(Number.Parse(value, Invariant)
            .PowWith(Number.Parse(exponent, Invariant)))), Is.EqualTo(expected)));

    [TestCase("30", "5343237290762.23107")]
    [TestCase("1000", "98503555700852349694443967612166156265846899266192289497640149569253192539122059673748903828151344496548190899376011346799149086527230644961631391830076412616160267584792283378096135783801394035711233413157003427584254326748970830158022683908969046452649864290066434972928235143267187950228282177794578110211160130259413056144319179186124362362607253075209440968747050435632116124218157880280188719965311979852922094754525023537108784.11338")]
    public void HyperbolicCosineIsAccurateAtLowPrecision(string value, string expected) =>
        AtPrecision(5, () =>
            Assert.That(Text(Number.Parse(value, Invariant).Cosh()), Is.EqualTo(expected)));

    [Test]
    public void ConstantsKeepGuardDigits() => AtPrecision(5, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(Value(Number.Pi.MultiplyWith(Number.CreateUnsafe(1_000_000)))),
                Is.EqualTo("3141592.65359"));
            Assert.That(Text(Value(Number.E.PowWith(Number.Ten))),
                Is.EqualTo("22026.46579"));
        }
    });

    [Test]
    public void QuotientMultipliedByItsDivisorIsWhole() => AtPrecision(5, () =>
    {
        var three = Number.CreateUnsafe(3);
        var one = Value(Value(Number.One.DivideWith(three)).MultiplyWith(three));
        var residue = Value(one.SubtractFrom(Number.One));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Text(one), Is.EqualTo("1"));
            Assert.That(Text(Value(one.Factorial())), Is.EqualTo("1"));
            Assert.That(Error(Number.One.DivideWith(residue)), Is.TypeOf<ZeroDivision>());
        }
    });

    [Test]
    public void SmallQuotientIsNotTreatedAsZero() => AtPrecision(5, () =>
    {
        var small = Value(Number.One.DivideWith(Number.CreateUnsafe(10_000_000_000)));

        Assert.That(Text(Value(Number.One.DivideWith(small))), Is.EqualTo("10000000000"));
    });

    [Test]
    public void TangentOfHalfPiIsUndefinedAtEveryPrecision([Values(0, 5, 20, 50)] int precision) =>
        AtPrecision(precision, () =>
        {
            var halfPi = Value(Number.Pi.DivideWith(Number.CreateUnsafe(2)));

            Assert.That(() => halfPi.Tan(), Throws.TypeOf<DivideByZeroException>());
        });

    [Test]
    public void PowerAboveTheWholeDigitLimitOverflows([Values("2000", "2000.5")] string exponent) =>
        AtPrecision(5, () =>
            Assert.That(() => Number.CreateUnsafe(2).PowWith(Number.Parse(exponent, Invariant)),
                Throws.TypeOf<OverflowException>()));

    [Test]
    public void ModuloKeepsTheSignOfTheDivisor() => AtPrecision(30, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Value(Number.CreateUnsafe(7).ModuloWith(Number.CreateUnsafe(-3))),
                Is.EqualTo(Number.CreateUnsafe(-2)));
            Assert.That(Value(Number.CreateUnsafe(-7).ModuloWith(Number.CreateUnsafe(3))),
                Is.EqualTo(Number.CreateUnsafe(2)));
            Assert.That(Value(Number.CreateUnsafe(-7).ModuloWith(Number.CreateUnsafe(-3))),
                Is.EqualTo(Number.CreateUnsafe(-1)));
        }
    });

    [Test]
    public void FactorialOfLargeIntegerIsExact() => AtPrecision(30, () =>
        Assert.That(
            Text(Value(Number.CreateUnsafe(30).Factorial())),
            Is.EqualTo("265252859812191058636308480000000")));

    [Test]
    public void LargeExponent() => AtPrecision(0, () =>
        Assert.That(
            Text(Value(Number.CreateUnsafe(10).PowWith(Number.CreateUnsafe(400)))),
                Is.EqualTo($"1{new string('0', 400)}")
            ));

    [Test]
    public void CustomDecimalFormatRoundsToTheRequestedPlaces() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("1.235", Invariant).ToString("0.00", Invariant),
                Is.EqualTo("1.24"));
            Assert.That(Number.Parse("1.2", Invariant).ToString("0.00", Invariant),
                Is.EqualTo("1.20"));
        }
    });

    [Test]
    public void CustomDecimalFormatTrimsOptionalTrailingZeros() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("1234.5", Invariant)
                .ToString("#,0.#####", Invariant), Is.EqualTo("1,234.5"));
            Assert.That(Number.Parse("1234.5", Invariant)
                .ToString("0.00##", Invariant), Is.EqualTo("1234.50"));
        }
    });

    [TestCase("1234568", "1.234568E+6")]
    [TestCase("-1234567.12345", "-1.23456712345E+6")]
    [TestCase("1267650600228229401496703205376", "1.267650600228229401496703205376E+30")]
    [TestCase("1000000", "1E+6")]
    public void ExactScientificFormatIsReadBackAsTheSameValue(string source, string expected) =>
        AtPrecision(5, () =>
        {
            var value = Number.Parse(source, Invariant);
            var text = value.ToString(Number.ExactScientificFormat, Invariant);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(text, Is.EqualTo(expected));
                Assert.That(Number.Parse(text, Invariant), Is.EqualTo(value));
            }
        });

    [Test]
    public void CustomDecimalFormatGroupsThousands() => AtPrecision(10, () =>
        Assert.That(Number.Parse("1234567.5", Invariant)
            .ToString("#,0.00", Invariant), Is.EqualTo("1,234,567.50")));

    [Test]
    public void CustomFormatAtZeroPrecisionRoundsToAnInteger() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("1234.5", Invariant)
                .ToString("#,0", Invariant), Is.EqualTo("1,235"));
            Assert.That(Number.Parse("1234.4", Invariant)
                .ToString("#,0", Invariant), Is.EqualTo("1,234"));
        }
    });

    [Test]
    public void CustomFormatAppliesTheNegativeSign() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("-12.5", Invariant)
                .ToString("#,0.#", Invariant), Is.EqualTo("-12.5"));
            Assert.That(Number.Parse("-12.5", Invariant)
                .ToString("#,0.0;(#,0.0)", Invariant), Is.EqualTo("(12.5)"));
        }
    });

    [Test]
    public void CustomScientificFormatShowsTheNormalizedExponent() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("1234.5", Invariant)
                .ToString("0.#####E+0", Invariant), Is.EqualTo("1.2345E+3"));
            Assert.That(Number.Parse("0.0012345", Invariant)
                .ToString("0.#####E+0", Invariant), Is.EqualTo("1.2345E-3"));
        }
    });

    [Test]
    public void CustomScientificFormatRoundsAndPadsTheExponent() => AtPrecision(10, () =>
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.Parse("999.5", Invariant)
                .ToString("0E+0", Invariant), Is.EqualTo("1E+3"));
            Assert.That(Number.Parse("1234", Invariant)
                .ToString("0.0E+00", Invariant), Is.EqualTo("1.2E+03"));
        }
    });

    [Test]
    public void CustomFormatUsesTheConfiguredSeparators() => AtPrecision(10, () =>
    {
        var info = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = "."
        };

        Assert.That(Number.Parse("1234.5", Invariant)
            .ToString("#,0.00", info), Is.EqualTo("1.234,50"));
    });

    [TestCase("255", NumeralSystem.Decimal, NumeralSystem.Hexadecimal, "FF")]
    [TestCase("FF", NumeralSystem.Hexadecimal, NumeralSystem.Binary, "11111111")]
    [TestCase("777", NumeralSystem.Octal, NumeralSystem.Hexadecimal, "1FF")]
    [TestCase("1010.1", NumeralSystem.Binary, NumeralSystem.Hexadecimal, "A.8")]
    public void ValueConvertedBetweenBasesParsesBackToTheSameValue(string value,
        NumeralSystem sourceBase, NumeralSystem targetBase, string expected)
    {
        Assert.That(Number.TryParse(value, sourceBase, out var number), Is.True);

        var converted = number.ToString(targetBase, decimalSeparator: '.',
            thousandSeparator: null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(converted, Is.EqualTo(expected));
            Assert.That(Number.TryParse(converted, targetBase, out var parsedBack), Is.True);
            Assert.That(parsedBack, Is.EqualTo(number));
        }
    }

    [TestCase(NumeralSystem.Binary)]
    [TestCase(NumeralSystem.Octal)]
    [TestCase(NumeralSystem.Hexadecimal)]
    public void FractionWrittenWithoutCyclesParsesBackAtMaximumPrecision(
        NumeralSystem numberBase) => AtPrecision(Number.MaxPrecision, () =>
    {
        var number = Number.Parse("0.12345678901234567890123456789012345678901234567891",
            Invariant);

        var text = number.ToString(numberBase, decimalSeparator: '.',
            thousandSeparator: null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.TryParse(text, numberBase, out var parsedBack), Is.True);
            Assert.That(parsedBack, Is.EqualTo(number));
        }
    });

    [TestCase("0.1", NumeralSystem.Binary, "0.00011")]
    [TestCase("0.1", NumeralSystem.Octal, "0.06315")]
    [TestCase("0.1", NumeralSystem.Hexadecimal, "0.1999A")]
    [TestCase("-0.1", NumeralSystem.Hexadecimal, "-0.1999A")]
    [TestCase("1.99", NumeralSystem.Binary, "10")]
    [TestCase("-0.001", NumeralSystem.Binary, "0")]
    [TestCase("4096.5", NumeralSystem.Hexadecimal, "1,000.8")]
    public void RoundedFractionHasAtMostTheConfiguredDigits(string value,
        NumeralSystem numberBase, string expected) => AtPrecision(5, () =>
        Assert.That(Number.Parse(value, Invariant).ToString(numberBase,
            decimalSeparator: '.', thousandSeparator: ',', roundFraction: true),
            Is.EqualTo(expected)));

    [Test]
    public void ExactFractionHasOnlyTheDigitsNeededToParseBack(
        [Values(0, 1, 5, 10, 50)] int precision,
        [Values(NumeralSystem.Binary, NumeralSystem.Octal, NumeralSystem.Hexadecimal)]
        NumeralSystem numberBase) => AtPrecision(precision, () =>
    {
        var oneSeventhDigits = string.Concat(Enumerable.Repeat("142857", 9))[..precision];
        var number = Number.Parse($"0.{oneSeventhDigits}0", Invariant);

        var text = number.ToString(numberBase, decimalSeparator: '.', thousandSeparator: null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.TryParse(text, numberBase, out var parsedBack), Is.True);
            Assert.That(parsedBack, Is.EqualTo(number));
            Assert.That(text, Has.Length.LessThanOrEqualTo(4 * precision + 3));
        }
    });

    [Test]
    public void NegativeValueWrittenWithSignParsesBack()
    {
        var number = Decimal(-255);

        var text = number.ToString(NumeralSystem.Hexadecimal, decimalSeparator: '.',
            thousandSeparator: null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("-FF"));
            Assert.That(Number.TryParse(text, NumeralSystem.Hexadecimal, out var parsedBack),
                Is.True);
            Assert.That(parsedBack, Is.EqualTo(number));
        }
    }

    [Test]
    public void ExpressionNumberIsParsedWithTheGivenSeparatorsInEveryBase()
    {
        var info = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
        };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Number.TryParse("A,8", NumeralSystem.Hexadecimal, info, out var hex),
                Is.True);
            Assert.That(hex, Is.EqualTo(Decimal(10.5m)));
            Assert.That(Number.TryParse("A.8", NumeralSystem.Hexadecimal, info, out _),
                Is.False);
            Assert.That(Number.TryParse("1.234,5", NumeralSystem.Decimal, info, out var dec),
                Is.True);
            Assert.That(dec, Is.EqualTo(Decimal(1234.5m)));
        }
    }

    [Test]
    public void EmptyGroupSeparatorFormatsAndParsesDigitsUngrouped()
    {
        var info = new NumberFormatInfo
        {
            NumberDecimalSeparator = ".",
            NumberGroupSeparator = string.Empty,
        };
        var number = Decimal(1234567.5m);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.ToString("#,0.#", info), Is.EqualTo("1234567.5"));
            Assert.That(Number.TryParse("1234567.5", NumeralSystem.Decimal, info, out var parsed),
                Is.True);
            Assert.That(parsed, Is.EqualTo(number));
        }
    }
}
