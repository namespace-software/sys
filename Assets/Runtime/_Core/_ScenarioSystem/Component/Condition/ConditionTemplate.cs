using System;
using _Core._ScenarioSystem;
using _Core._ScenarioSystem.Component;
using _Core._ScenarioSystem.Component.Condition;
using Sirenix.OdinInspector;
using UnityEngine;

[Flags]
public enum ConditionTemplateOverride
{
    None = 0,
    ServiceType = 1 << 0,
    MistakeType = 1 << 1,
    PenaltyPoints = 1 << 2,
    StartInstructions = 1 << 3,
    SuccessInstructions = 1 << 4,
    MistakeInstructions = 1 << 5,
    ActivateEffectsAnyway = 1 << 6,
    ActivateObjectsAnyway = 1 << 7,
    All = ServiceType | MistakeType | PenaltyPoints | StartInstructions |
          SuccessInstructions | MistakeInstructions | ActivateEffectsAnyway |
          ActivateObjectsAnyway
}

/// <summary>
/// Общий набор настроек для нескольких ConditionBase.
/// Сценовые ссылки, UnityEvent, зависимости и runtime-состояние намеренно не входят в шаблон.
/// </summary>
[CreateAssetMenu(
    fileName = "ConditionTemplate",
    menuName = "Scenario/Condition Template",
    order = 20)]
public sealed class ConditionTemplate : ScriptableObject
{
    [TitleGroup("General")]
    [SerializeField] private ServiceType _serviceType;

    [TitleGroup("General")]
    [SerializeField] private EnumMistakeType _mistakeType;

    [TitleGroup("General")]
    [SerializeField] private int _penaltyPoints;

    [TitleGroup("Instructions/Start")]
    [SerializeField] private InstructionDataCondition _startInstructions =
        new InstructionDataCondition();

    [TitleGroup("Instructions/Success")]
    [SerializeField] private InstructionDataBase _successInstructions =
        new InstructionDataBase();

    [TitleGroup("Instructions/Mistake")]
    [SerializeField] private InstructionDataBase _mistakeInstructions =
        new InstructionDataBase();

    [TitleGroup("Visual Hints")]
    [SerializeField] private bool _activateEffectsAnyway;

    [TitleGroup("Visual Hints")]
    [SerializeField] private bool _activateObjectsAnyway;

    public ServiceType ServiceType => _serviceType;
    public EnumMistakeType MistakeType => _mistakeType;
    public int PenaltyPoints => _penaltyPoints;

    /// <summary>Заполняет шаблон общими настройками выбранного Condition.</summary>
    public void CaptureFrom(ConditionBase condition)
    {
        if (condition == null)
            throw new ArgumentNullException(nameof(condition));

        _serviceType = condition.ServiceType;
        _mistakeType = condition.mistakeType;
        _penaltyPoints = condition.penaltyPoints;
        _startInstructions = Clone(condition.startInstructions);
        _successInstructions = Clone(condition.successInstructions);
        _mistakeInstructions = Clone(condition.mistakeInstructions);
        _activateEffectsAnyway = condition.visualHints != null &&
                                 condition.visualHints.activateEffectsAnyway;
        _activateObjectsAnyway = condition.visualHints != null &&
                                 condition.visualHints.activateObjectsAnyway;
    }

    /// <summary>
    /// Копирует только разрешённые настройки. Ни один объект данных не разделяется
    /// между Condition и ScriptableObject: инструкции клонируются.
    /// </summary>
    public void ApplyTo(ConditionBase condition, ConditionTemplateOverride overrides)
    {
        if (condition == null)
            return;

        if (!overrides.HasFlag(ConditionTemplateOverride.ServiceType))
            condition.ServiceType = _serviceType;

        if (!overrides.HasFlag(ConditionTemplateOverride.MistakeType))
            condition.mistakeType = _mistakeType;

        if (!overrides.HasFlag(ConditionTemplateOverride.PenaltyPoints))
            condition.penaltyPoints = _penaltyPoints;

        if (!overrides.HasFlag(ConditionTemplateOverride.StartInstructions))
            condition.startInstructions = Clone(_startInstructions);

        if (!overrides.HasFlag(ConditionTemplateOverride.SuccessInstructions))
            condition.successInstructions = Clone(_successInstructions);

        if (!overrides.HasFlag(ConditionTemplateOverride.MistakeInstructions))
            condition.mistakeInstructions = Clone(_mistakeInstructions);

        // Списки HighlightEffect и GameObject всегда остаются индивидуальными
        // ссылками конкретного Condition.
        if (!overrides.HasFlag(ConditionTemplateOverride.ActivateEffectsAnyway) ||
            !overrides.HasFlag(ConditionTemplateOverride.ActivateObjectsAnyway))
        {
            if (condition.visualHints == null)
                condition.visualHints = new VisualHints();

            if (!overrides.HasFlag(ConditionTemplateOverride.ActivateEffectsAnyway))
                condition.visualHints.activateEffectsAnyway = _activateEffectsAnyway;

            if (!overrides.HasFlag(ConditionTemplateOverride.ActivateObjectsAnyway))
                condition.visualHints.activateObjectsAnyway = _activateObjectsAnyway;
        }
    }

    private static InstructionDataCondition Clone(InstructionDataCondition source)
    {
        if (source == null)
            return null;

        return new InstructionDataCondition
        {
            instructionClip = source.instructionClip,
            instructionText = source.instructionText,
            instructionRepeatDelay = source.instructionRepeatDelay
        };
    }

    private static InstructionDataBase Clone(InstructionDataBase source)
    {
        if (source == null)
            return null;

        return new InstructionDataBase
        {
            instructionClip = source.instructionClip,
            instructionText = source.instructionText
        };
    }
}
