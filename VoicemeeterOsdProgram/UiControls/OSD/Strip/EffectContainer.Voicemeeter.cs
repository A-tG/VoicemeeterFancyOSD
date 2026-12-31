using VoicemeeterOsdProgram.Core.Types;
using System.Windows;
using VoicemeeterOsdProgram.Types;
using System;

namespace VoicemeeterOsdProgram.UiControls.OSD.Strip;

partial class EffectContainer : IOsdChildElement
{
    public IOsdRootElement OsdParent { get; set; }

    public Func<bool> IsAlwaysVisible { get; set; } = () => false;

    public Func<bool> IsNeverShow { get; set; } = () => false;

    private VoicemeeterNumParam m_vmParam;

    public VoicemeeterNumParam VmParameter
    {
        get => m_vmParam;
        set
        {
            if (value is null)
            {
                if (m_vmParam is not null)
                {
                    m_vmParam.ReadValueChanged -= OnVmValueChanged;
                    m_vmParam.ValueRead -= OnVmValueRead;
                    EffectSlider.ValueChanged -= OnSliderValueChanged;
                    m_vmParam = null;
                }
                return;
            }

            m_vmParam = value;
            EffectSlider.Value = m_vmParam.Value;
            m_vmParam.ReadValueChanged += OnVmValueChanged;
            m_vmParam.ValueRead += OnVmValueRead;
            EffectSlider.ValueChanged += OnSliderValueChanged;
        }
    }

    private void OnVmValueRead(object sender, ValOldNew<float> e)
    {
        // using flag to prevent triggering OnSliderValueChanged
        EffectSlider.isCustomFlag = true;
        EffectSlider.Value = e.newVal;
        EffectSlider.isCustomFlag = false;
    }

    private void OnVmValueChanged(object sender, ValOldNew<float> e)
    {
        bool hasOsdParent = OsdParent is not null;
        if (hasOsdParent)
        {
            OsdParent.HasChangesFlag = true;
        }

        if (!IsNeverShow())
        {
            Visibility = Visibility.Visible;
            Highlight();
            if (hasOsdParent)
            {
                OsdParent.HasAnyChildVisibleFlag = true;
            }
        }
    }

    private void OnSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        var s = sender as ClrChangeSlider;
        if ((s is null) || s.isCustomFlag) return;

        m_vmParam.Write((float)e.NewValue);
    }
}
