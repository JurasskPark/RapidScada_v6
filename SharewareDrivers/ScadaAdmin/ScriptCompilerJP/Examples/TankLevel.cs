#region Tank level

/// <summary>
/// Calculates the water level from a 4–20 mA signal.
/// <para>Вычисляет уровень воды по сигналу датчика 4–20 мА.</para>
/// </summary>
/// <param name="heightMeters">Tank height, m. <para>Высота бака, м.</para></param>
/// <param name="fillPercent">Fill level, %. <para>Заполнение, %.</para></param>
/// <returns>Level in metres and status. <para>Уровень в метрах и статус.</para></returns>
public CnlData TankLevel(double heightMeters, out double fillPercent)
{
    const double MinCurrent = 4.0;  // пустой бак, мА
    const double MaxCurrent = 20.0; // полный бак, мА

    double range = MaxCurrent - MinCurrent;       // диапазон датчика, мА
    double ratio = (CnlVal - MinCurrent) / range; // доля шкалы
    ratio = Math.Clamp(ratio, 0.0, 1.0);

    fillPercent = ratio * 100;
    return new CnlData(heightMeters * ratio, CnlStat);
}

#endregion Tank level