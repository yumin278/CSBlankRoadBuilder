namespace BlankRoadBuilder.Domain.Options;

public class OptionCategory
{
	public const string MARKINGS = "Markings";
	public const string PROPS = "Props & Trees";
	public const string DESIGN = "Road Design";
	public const string OTHER = "Others";

	public static string GetLocalizedName(string? category)
        {
                return category switch
                {
                        MARKINGS => BlankRoadBuilder.Util.Locale.Get("Cat_Markings", MARKINGS),
                        PROPS => BlankRoadBuilder.Util.Locale.Get("Cat_Props", PROPS),
                        DESIGN => BlankRoadBuilder.Util.Locale.Get("Cat_Design", DESIGN),
                        OTHER => BlankRoadBuilder.Util.Locale.Get("Cat_Others", OTHER),
                        _ => category ?? string.Empty
                };
        }

        public static string GetIcon(string? category)
	{
		return category switch
		{
			MARKINGS => "I_Markings.png",
			PROPS => "I_Props.png",
			DESIGN => "I_RoadDesign.png",
			OTHER => "I_Other.png",
			_ => ""
		};
	}
}
