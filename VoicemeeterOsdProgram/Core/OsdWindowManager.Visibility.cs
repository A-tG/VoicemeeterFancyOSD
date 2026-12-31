using System.Windows;
using VoicemeeterOsdProgram.Options;
using VoicemeeterOsdProgram.UiControls.OSD.Strip;

namespace VoicemeeterOsdProgram.Core;

partial class OsdWindowManager
{
    private static bool UpdateOsdElementsVis()
    {
        m_wpfControl.AllowAutoUpdateSeparators = false;

        bool hasAnyElementVisible = false;
        var children = m_wpfControl.MainContent.Children;
        var len = children.Count;
        for (int i = 0; i < len; i++)
        {
            var strip = (StripControl)children[i];

            bool changesFlag = strip.HasChangesFlag;
            bool visChildrenFlag = strip.HasAnyChildVisibleFlag;
            if (!changesFlag || !visChildrenFlag) continue;

            bool isIgnore = OptionsStorage.Osd.IgnoreStripsIndexes.Contains((uint)i);
            if (isIgnore) continue;

            strip.Visibility = Visibility.Visible;
            UpdateAlwaysVisibleElements(strip);
            hasAnyElementVisible = true;
        }

        m_wpfControl.UpdateSeparators();
        m_wpfControl.AllowAutoUpdateSeparators = true;

        m_wpfControl.UpdateLayout();

        return hasAnyElementVisible;
    }

    private static void UpdateAlwaysVisibleElements(StripControl strip)
    {
        var options = OptionsStorage.Osd;
        foreach (ButtonContainer btnCont in strip.BusBtnsContainer.Children)
        {
            if (btnCont.IsAlwaysVisible())
            {
                btnCont.Visibility = Visibility.Visible;
            }
        }
        foreach (ButtonContainer btnCont in strip.ControlBtnsContainer.Children)
        {
            if (btnCont.IsAlwaysVisible())
            {
                btnCont.Visibility = Visibility.Visible;
            }
        }

        if (strip.FaderCont.IsAlwaysVisible())
        {
            strip.FaderCont.Visibility = Visibility.Visible;
        }
        if (strip.LimiterCont.IsAlwaysVisible())
        {
            strip.LimiterCont.Visibility = Visibility.Visible;
        }
        foreach (EffectContainer effect in strip.EffectsContainer.Children)
        {
            if (effect.IsAlwaysVisible())
            {
                effect.Visibility = Visibility.Visible;
            }
        }
    }

    private static void ApplyVisibilityToOsdElements(Visibility vis)
    {
        m_wpfControl.AllowAutoUpdateSeparators = false;

        var children = m_wpfControl.MainContent.Children;
        foreach (StripControl strip in children)
        {
            strip.Visibility = vis;
            strip.FaderCont.Visibility = vis;
            strip.LimiterCont.Visibility = vis;
            foreach (EffectContainer effect in strip.EffectsContainer.Children)
            {
                effect.Visibility = vis;
            }
            foreach (ButtonContainer btnCont in strip.BusBtnsContainer.Children)
            {
                btnCont.Visibility = vis;
            }
            foreach (ButtonContainer btnCont in strip.ControlBtnsContainer.Children)
            {
                btnCont.Visibility = vis;
            }
            foreach (ButtonContainer btnCont in strip.AdditionalControlBtns.Children)
            {
                btnCont.Visibility = vis;
            }
        }

        m_wpfControl.UpdateSeparators();
        m_wpfControl.AllowAutoUpdateSeparators = true;
    }
}
