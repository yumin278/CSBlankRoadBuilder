using BlankRoadBuilder.Domain.Options;
using BlankRoadBuilder.Util;
using ModsCommon;
using System.Globalization;

using ColossalFramework.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using UnityEngine;

namespace BlankRoadBuilder.UI.Options;
internal class GeneralOptions : OptionsPanelBase
{
	public override string TabName { get; } = Locale.Get("Tab_General", "General");

	private struct Setting
	{
		public PropertyInfo Property { get; set; }
		public ModOptionsAttribute? Info { get; set; }
	}

	public GeneralOptions(UITabstrip tabStrip, int tabIndex, int tabCount) : base(tabStrip, tabIndex, tabCount)
	{
		var settings = typeof(ModOptions).GetProperties(BindingFlags.Public | BindingFlags.Static).Select(x => new Setting { Property = x, Info = Attribute.GetCustomAttribute(x, typeof(ModOptionsAttribute)) as ModOptionsAttribute }).ToList();
		var first = true;

		foreach (var grp in settings.GroupBy(x => x.Info?.Category))
		{
			if (first)
			{
				first = false;
			}
			else
			{
				yPos += 7;
			}

			var icon = _panel.AddUIComponent<UISprite>();
			icon.atlas = ResourceUtil.GetAtlas(OptionCategory.GetIcon(grp.Key));
			icon.spriteName = "normal";
			icon.size = new Vector2(32, 32);
			icon.relativePosition = new Vector2(Margin, yPos + ((30 - 32) / 2));

			var title = _panel.AddUIComponent<UILabel>();
			title.text = OptionCategory.GetLocalizedName(grp.Key).ToUpper();
			title.textScale = 1.4F;
			title.font = UIFonts.SemiBold;
			title.autoSize = true;
			title.relativePosition = new Vector2(32 + (2 * Margin), yPos + ((30 - title.height) / 2));

			yPos += 50;

			foreach (var setting in grp)
			{
				if (GenerateSettingComponent(setting) is UIComponent component)
				{
					if (!string.IsNullOrEmpty(Locale.Get($"Opt_{setting.Property.Name}_Desc", setting.Info?.Description ?? string.Empty)))
					{
						component.tooltip = Locale.Get($"Opt_{setting.Property.Name}_Desc", setting.Info?.Description ?? string.Empty);
					}
				}
			}
		}
                AddLanguageSelector();

                var resetButton = _panel.AddUIComponent<SlickButton>();
		resetButton.size = new Vector2(230, 30);
		resetButton.relativePosition = new Vector2(32 + (2 * Margin), yPos - 50);
		resetButton.text = Locale.Get("Btn_ResetGeneral", "Reset all General settings");
		resetButton.SetIcon("I_Undo.png");
		resetButton.eventClicked += ResetButton_eventClicked;
	}

	private void ResetButton_eventClicked(UIComponent component, UIMouseEventParameter eventParam)
	{
		foreach (var item in ResetActions)
		{
			item();
		}
	}

	private readonly List<Action> ResetActions = new();

	private object? GenerateSettingComponent(Setting setting)
	{
		if (setting.Info == null)
		{
			return null;
		}

		if (setting.Property.PropertyType == typeof(string))
		{
			var textfield = AddTextField(Locale.Get($"Opt_{setting.Property.Name}_Name", setting.Info.Name), getValue<string>(setting.Property));

			textfield.eventTextChanged += (s, v) => setSettingValue(setting.Property, v);

			textfield.relativePosition = new Vector2(textfield.relativePosition.x + 40, textfield.relativePosition.y);

			ResetActions.Add(() => textfield.text = (string)setting.Info.DefaultValue);

			return textfield;
		}

		if (setting.Property.PropertyType.IsEnum)
		{
			var enumVales = getEnumValues(setting.Property.PropertyType);

			var dropDown = AddDropdown(Locale.Get($"Opt_{setting.Property.Name}_Name", setting.Info.Name), enumVales.Values.ToArray(), enumVales.Keys.ToList().IndexOf(getValue<int>(setting.Property)));

			dropDown.eventSelectedIndexChanged += (s, v) => setSettingValue(setting.Property, enumVales.Keys.ToList()[v]);

			dropDown.relativePosition = new Vector2(dropDown.relativePosition.x + 40, dropDown.relativePosition.y);

			ResetActions.Add(() => dropDown.selectedIndex = enumVales.Keys.ToList().IndexOf((int)setting.Info.DefaultValue));

			return dropDown;
		}

		if (setting.Property.PropertyType == typeof(bool))
		{
			var checkbox = AddCheckbox(Locale.Get($"Opt_{setting.Property.Name}_Name", setting.Info.Name), getValue<bool>(setting.Property));

			checkbox.eventCheckChanged += (s, v) => setSettingValue(setting.Property, v);

			checkbox.relativePosition = new Vector2(checkbox.relativePosition.x + 40, checkbox.relativePosition.y);

			ResetActions.Add(() => checkbox.isChecked = (bool)setting.Info.DefaultValue);

			yPos += 2;

			return checkbox;
		}

		if (setting.Property.PropertyType == typeof(float) || setting.Property.PropertyType == typeof(int))
		{
			yPos += 3;
			var slider = AddSlider(Locale.Get($"Opt_{setting.Property.Name}_Name", setting.Info.Name), setting.Info.MinValue, setting.Info.MaxValue, setting.Info.Step, getValue<float>(setting.Property), setting.Info.MeasurementUnit);

			slider.eventValueChanged += (s, v) => setSettingValue(setting.Property, v);

			slider.relativePosition = new Vector2(slider.relativePosition.x + 40, slider.relativePosition.y);

			ResetActions.Add(() => slider.value = (float)setting.Info.DefaultValue);

			yPos += 5;

			return slider;
		}

		return null;

		static t? getValue<t>(PropertyInfo property) => (t)property.GetValue(null, null);

		static void setSettingValue(PropertyInfo property, object value) => property.SetValue(null, property.PropertyType.IsEnum ? Enum.ToObject(property.PropertyType, value) : Convert.ChangeType(value, property.PropertyType), null);

		static Dictionary<int, string> getEnumValues(Type enumType) => Enum.GetValues(enumType).Cast<object>().ToDictionary(x => (int)x, x => Locale.Get($"Enum_{enumType.Name}_{x}", x.ToString().FormatWords()));
	}


        private sealed class LanguageOption
        {
                public string Code { get; set; }
                public string Label { get; set; }

                public LanguageOption(string code, string label)
                {
                        Code = code;
                        Label = label;
                }
        }

                        private void AddLanguageSelector()
        {
                yPos += 28;

                var title = _panel.AddUIComponent<UILabel>();
                title.text = Locale.Get("Opt_Language_Category", "LANGUAGE").ToUpper();
                title.textScale = 1.4F;
                title.font = UIFonts.SemiBold;
                title.autoSize = true;
                title.relativePosition = new Vector2(32 + (2 * Margin), yPos);

                yPos += 44;

                var entries = new List<LanguageOption>
                {
                        new LanguageOption(string.Empty, Locale.Get("Opt_Language_GameDefault", "Game Default (Automatic)")),
                        new LanguageOption("en-US", "English"),
                        new LanguageOption("pt-BR", "Português (Brasil)"),
                        new LanguageOption("es", "Español"),
                        new LanguageOption("it", "Italiano"),
                        new LanguageOption("zh-CN", "简体中文 (zh-CN)"),
                        new LanguageOption("zh-TW", "繁體中文 (zh-TW)")
                };

                var currentLocale = ModsCommon.BaseSettings<BlankRoadBuilderMod>.Locale.value ?? string.Empty;
                var selectedIndex = entries.FindIndex(e => string.Equals(e.Code, currentLocale, StringComparison.OrdinalIgnoreCase));
                if (selectedIndex < 0)
                        selectedIndex = 0;

                var labels = entries.Select(e => e.Label).ToArray();
                var dropDown = AddDropdown(Locale.Get("Opt_Language_Name", "Language"), labels, selectedIndex);
                dropDown.relativePosition = new Vector2(32 + (2 * Margin), dropDown.relativePosition.y);
                dropDown.tooltip = Locale.Get("Opt_Language_Desc", "Choose a specific language for Road Builder or follow the game language.");

                dropDown.eventSelectedIndexChanged += (s, idx) =>
                {
                        if (idx < 0 || idx >= entries.Count)
                                return;

                        var chosenCode = entries[idx].Code;
                        ModsCommon.BaseSettings<BlankRoadBuilderMod>.Locale.value = chosenCode;

                        var modInstance = SingletonMod<BlankRoadBuilderMod>.Instance;
                        modInstance?.ChangeLocale();

                        if (modInstance?.Culture != null)
                        {
                                BlankRoadBuilder.Localize.Culture = modInstance.Culture;
                        }
                        else if (string.IsNullOrEmpty(chosenCode))
                        {
                                BlankRoadBuilder.Localize.Culture = CultureInfo.CurrentUICulture;
                        }
                        else
                        {
                                try
                                {
                                        BlankRoadBuilder.Localize.Culture = new CultureInfo(chosenCode);
                                }
                                catch { }
                        }
                };

                yPos += 62;
        }
}






