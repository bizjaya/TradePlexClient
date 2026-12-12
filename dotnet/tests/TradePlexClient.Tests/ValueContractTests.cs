using System.Text.Json;
using TradePlex;
using Xunit;

namespace TradePlex.Tests;

public sealed class ValueContractTests
{
    private const string Native = """
        {"Numbers":{"SYMSTG.BNLOT":{"Mode":"RANGE","Val":0.02,"Min":0.01,"Max":0.1}},"Signals":{},"Trends":{"SigWarm.BuyTrd":{"Mode":"STRAT","Val":null,"Min":null,"Max":"NU"}},"Confidence":{},"Methods":{"BAMODE":{"Mode":"STRAT","Val":"WDCA","Opts":["WDCA","GDCA"]}},"NewsFilter":{"Mode":"FIXED","Val":false}}
        """;

    [Fact]
    public void NativeValuesRetainOwnershipNullableStepsAndBooleanChoices()
    {
        var values = JsonSerializer.Deserialize<DtoFtrdValues>(Native, FinHttpTransport.ReadOptions)!;
        Assert.Equal(BotValMode.RANGE, values.Numbers!["SYMSTG.BNLOT"].Mode);
        Assert.Equal(0.01, values.Numbers["SYMSTG.BNLOT"].Min);
        Assert.Null(values.Trends!["SigWarm.BuyTrd"].Val);
        Assert.Null(values.Trends["SigWarm.BuyTrd"].Min);
        Assert.Equal(Trend.NU, values.Trends["SigWarm.BuyTrd"].Max);
        Assert.Equal(AMode.WDCA, values.Methods!["BAMODE"].Val);
        Assert.False(values.NewsFilter!.Val);
        var roundTrip = JsonSerializer.Deserialize<DtoFtrdValues>(JsonSerializer.Serialize(values, FinHttpTransport.WriteOptions), FinHttpTransport.ReadOptions)!;
        Assert.Equal(values.Methods["BAMODE"].Opts, roundTrip.Methods!["BAMODE"].Opts);
        Assert.Equal(BotValMode.STRAT, roundTrip.Trends!["SigWarm.BuyTrd"].Mode);
    }

    [Fact]
    public void EarlyTrailCloseAndMoneyMethodsReadAsTheirOwnMembers()
    {
        var order = JsonSerializer.Deserialize<DtoFxsOrdr>("""{"OID":9,"CRSN":"ETRAIL"}""", FinHttpTransport.ReadOptions)!;
        Assert.Equal(FxsCloseReason.ETRAIL, order.CRSN);
        var symbol = JsonSerializer.Deserialize<DtoEASymStg>("""{"BAMODE":"FIXD","SAMODE":"COPY","BALLOWED":["FIXD","COPY"]}""", FinHttpTransport.ReadOptions)!;
        Assert.Equal(AMode.FIXD, symbol.BAMODE);
        Assert.Equal(AMode.COPY, symbol.SAMODE);
        Assert.Equal([AMode.FIXD, AMode.COPY], symbol.BALLOWED);
        Assert.Equal(5, (int)AMode.FIXD);
        Assert.Contains("\"BAMODE\":\"FIXD\"", JsonSerializer.Serialize(symbol, FinHttpTransport.WriteOptions));
        var current = JsonSerializer.Deserialize<DtoEASymStg>("""{"BAMODE":"DYNM","SAMODE":"HOOK"}""", FinHttpTransport.ReadOptions)!;
        Assert.Equal(AMode.DYNM, current.BAMODE);
        Assert.Equal(AMode.HOOK, current.SAMODE);
        Assert.Equal(9, (int)AMode.DYNM);
        Assert.Equal(8, (int)AMode.HOOK);
        Assert.Contains("\"BAMODE\":\"DYNM\"", JsonSerializer.Serialize(current, FinHttpTransport.WriteOptions));
        var straddle = JsonSerializer.Deserialize<DtoEASymStg>("""{"BAMODE":"STRA"}""", FinHttpTransport.ReadOptions)!;
        Assert.Equal(AMode.STRA, straddle.BAMODE);
        Assert.Equal(7, (int)AMode.STRA);
        Assert.Contains("\"BAMODE\":\"STRA\"", JsonSerializer.Serialize(straddle, FinHttpTransport.WriteOptions));

        var armed = JsonSerializer.Deserialize<DtoFxsOrdr>("""{"ACT":"ARM"}""", FinHttpTransport.ReadOptions)!;
        Assert.Equal(FxsOrderAction.ARM, armed.ACT);
        Assert.Contains("\"ACT\":\"ARM\"", JsonSerializer.Serialize(armed, FinHttpTransport.WriteOptions));
    }

    [Fact]
    public void AccountAndPairPatchesCarryOrdinaryValueEdits()
    {
        var values = JsonSerializer.Deserialize<DtoFtrdValues>(Native, FinHttpTransport.ReadOptions)!;
        var account = new CmdApiFxsAcctPatch { Values = values };
        var pair = new CmdApiFxsPairPatch { Values = values };
        Assert.Contains("\"Values\":", JsonSerializer.Serialize(account, FinHttpTransport.WriteOptions));
        Assert.Contains("\"Values\":", JsonSerializer.Serialize(pair, FinHttpTransport.WriteOptions));
        Assert.Equal(values.Numbers["SYMSTG.BNLOT"].Max,
            JsonSerializer.Deserialize<CmdApiFxsAcctPatch>(JsonSerializer.Serialize(account, FinHttpTransport.WriteOptions), FinHttpTransport.ReadOptions)!.Values!.Numbers!["SYMSTG.BNLOT"].Max);
    }
}
