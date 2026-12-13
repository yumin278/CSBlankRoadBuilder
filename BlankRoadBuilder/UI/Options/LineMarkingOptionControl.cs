using BlankRoadBuilder.Domain;
using BlankRoadBuilder.Domain.Options;
using BlankRoadBuilder.Util.Markings;

namespace BlankRoadBuilder.UI.Options;

internal class LineDropDown : EnumDropDown<MarkingLineType> { }
internal class LineMarkingOptionControl : CustomMarkingOptionControl<LineDropDown, MarkingLineType>
{
	public MarkingType MarkingType { get; private set; }

	private SavedLineOption Value = new((GenericMarkingType)(-1), Util.Markings.MarkingType.IMT);

	public void Init(MarkingType markingType, GenericMarkingType genericMarkingType, SavedLineOption value)
	{
		MarkingType = markingType;
		Value = value;

		Init(GetTitle(genericMarkingType), GetDescription(genericMarkingType), value.Color, value.MarkingType, value.LineWidth, value.DashLength, value.DashSpace);
	}

	protected override void SetVisibilityOfControls()
	{
		SetColorVisibility(Value.MarkingType != MarkingLineType.None);

		if (lineWidthTB != null)
			lineWidthTB.isVisible = Value.MarkingType != MarkingLineType.None;

		if (dashWidthTB != null)
			dashWidthTB.isVisible = Value.MarkingType is MarkingLineType.ZigZag or MarkingLineType.Dashed or MarkingLineType.DashedDouble or MarkingLineType.DashedSolid or MarkingLineType.SolidDashed;

		if (dashSpaceTB != null)
			dashSpaceTB.isVisible = Value.MarkingType is MarkingLineType.Dashed or MarkingLineType.DashedDouble or MarkingLineType.DashedSolid or MarkingLineType.SolidDashed;

		base.SetVisibilityOfControls();
	}

	protected override void SetMarkingStyle(MarkingLineType val)
	{
		Value.MarkingType = val;

		SetVisibilityOfControls();
	}

	public override void ResetMarking()
	{
		var vanilla = MarkingStyleUtil._markings(ModOptions.MarkingsStyle == MarkingStyle.Custom ? MarkingStyle.Vanilla : ModOptions.MarkingsStyle, MarkingType);

		if (vanilla != null && vanilla.ContainsKey(Value.GenericMarking))
			Value.Set(vanilla[Value.GenericMarking]);
		else
			Value.Set(new MarkingStyleUtil.LineInfo());

		dropDown!.SelectedObject = Value.MarkingType;
		lineWidthTB!.Value = Value.LineWidth;
		dashWidthTB!.Value = Value.DashLength;
		dashSpaceTB!.Value = Value.DashSpace;
		rTB!.Value = (byte)Value.R;
		gTB!.Value = (byte)Value.G;
		bTB!.Value = (byte)Value.B;
		aTB!.Value = (byte)Value.A;
	}

	protected override void SetColorR(byte val)
	{
		Value.R = val;
	}

	protected override void SetColorG(byte val)
	{
		Value.G = val;
	}

	protected override void SetColorB(byte val)
	{
		Value.B = val;
	}

	protected override void SetColorA(byte val)
	{
		Value.A = val;
	}

	protected override void SetLineWidth(float val)
	{
		Value.LineWidth = val;
	}

	protected override void SetDashWidth(float val)
	{
		Value.DashLength = val;
	}

	protected override void SetDashSpace(float val)
	{
		Value.DashSpace = val;
	}

	private string GetTitle(GenericMarkingType key)
	{
		return key switch
		{
			GenericMarkingType.End => BlankRoadBuilder.Util.Locale.Get("Mark_Border", "Border"),
			GenericMarkingType.Parking => BlankRoadBuilder.Util.Locale.Get("Mark_Parking", "Parking"),
			GenericMarkingType.Normal | GenericMarkingType.Soft => BlankRoadBuilder.Util.Locale.Get("Mark_Separator", "Separator"),
			GenericMarkingType.Normal | GenericMarkingType.Hard => BlankRoadBuilder.Util.Locale.Get("Mark_StrictSeparator", "Strict Separator"),
			GenericMarkingType.Flipped | GenericMarkingType.Hard => BlankRoadBuilder.Util.Locale.Get("Mark_Divider", "Divider"),
			GenericMarkingType.Flipped | GenericMarkingType.End => BlankRoadBuilder.Util.Locale.Get("Mark_Center", "Center"),
			GenericMarkingType.Normal | GenericMarkingType.Bike => BlankRoadBuilder.Util.Locale.Get("Mark_BikeSeparator", "Bike Separator"),
			GenericMarkingType.Flipped | GenericMarkingType.Bike => BlankRoadBuilder.Util.Locale.Get("Mark_BikeDivider", "Bike Divider"),
			GenericMarkingType.Normal | GenericMarkingType.Tram => BlankRoadBuilder.Util.Locale.Get("Mark_TramSeparator", "Tram Separator"),
			GenericMarkingType.Flipped | GenericMarkingType.Tram => BlankRoadBuilder.Util.Locale.Get("Mark_TramDivider", "Tram Divider"),
			_ => key.ToString(),
		};
	}

	private string GetDescription(GenericMarkingType key)
	{
		return key switch
		{
			GenericMarkingType.End => BlankRoadBuilder.Util.Locale.Get("Mark_BorderDesc", "Used between two different lane types"),
			GenericMarkingType.Parking => BlankRoadBuilder.Util.Locale.Get("Mark_ParkingDesc", "Used between a parking and vehicle lane"),
			GenericMarkingType.Normal | GenericMarkingType.Soft => BlankRoadBuilder.Util.Locale.Get("Mark_SeparatorDesc", "Used between two vehicle lanes going in the same direction"),
			GenericMarkingType.Normal | GenericMarkingType.Hard => BlankRoadBuilder.Util.Locale.Get("Mark_StrictSeparatorDesc", "Used between two different vehicle lanes types going in the same direction"),
			GenericMarkingType.Flipped | GenericMarkingType.Hard => BlankRoadBuilder.Util.Locale.Get("Mark_DividerDesc", "Used between two vehicle lanes going in the opposite direction"),
			GenericMarkingType.Flipped | GenericMarkingType.End => BlankRoadBuilder.Util.Locale.Get("Mark_CenterDesc", "Used between a vehicle lane and a filler on its left"),
			GenericMarkingType.Normal | GenericMarkingType.Bike => BlankRoadBuilder.Util.Locale.Get("Mark_BikeSeparatorDesc", "Used between two bike lanes going in the same direction"),
			GenericMarkingType.Flipped | GenericMarkingType.Bike => BlankRoadBuilder.Util.Locale.Get("Mark_BikeDividerDesc", "Used between two bike lanes going in the opposite direction"),
			GenericMarkingType.Normal | GenericMarkingType.Tram => BlankRoadBuilder.Util.Locale.Get("Mark_TramSeparatorDesc", "Used between two tram lanes going in the same direction"),
			GenericMarkingType.Flipped | GenericMarkingType.Tram => BlankRoadBuilder.Util.Locale.Get("Mark_TramDividerDesc", "Used between two tram lanes going in the opposite direction"),
			_ => string.Empty,
		};
	}
}

