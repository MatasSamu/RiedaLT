namespace RiedaLT.Api.Services;

public static class AdditionalServiceRules
{
    public record ServiceRule(
        string Description,
        int MaxQuantity
    );

    public static ServiceRule GetRule(string name)
    {
        return name.Trim().ToLowerInvariant() switch
        {
            "vaikiška kėdutė" => new ServiceRule(
                "Automobilinė kėdutė vaikams, parenkama pagal vaiko ūgį ir svorį.",
                4
            ),

            "gps navigacija" => new ServiceRule(
                "Navigacijos įrenginys, padedantis planuoti maršrutą ir lengviau pasiekti kelionės tikslą.",
                1
            ),

            "papildomas vairuotojas" => new ServiceRule(
                "Galimybė į nuomos sutartį įtraukti dar vieną vairuotoją ir dalintis vairavimu kelionės metu.",
                1
            ),

            "papildomas draudimas" => new ServiceRule(
                "Papildoma draudimo apsauga pagal automobilio nuomos sutartyje nustatytas sąlygas.",
                1
            ),

            _ => new ServiceRule(
                "Papildoma automobilio nuomos paslauga.",
                1
            )
        };
    }
}