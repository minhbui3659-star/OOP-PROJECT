using System.Globalization;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>Sinh mã MS-, BR-, WO-.</summary>
internal static class IdGenerator
{
    /// <summary>Số lớn nhất cộng 1, giữ độ dài: MS-09 → MS-10.</summary>
    public static string NextId<T>(IReadOnlyList<T> items, string prefix, int defaultDigits) where T : class, IEntity
    {
        var start = prefix + "-";
        var max = 0;
        var digits = defaultDigits;

        foreach (var id in items.Select(i => i.Id).Where(id => id.StartsWith(start, StringComparison.Ordinal)))
        {
            var tail = id[start.Length..];
            if (int.TryParse(tail, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > max)
            {
                max = number;
                digits = tail.Length;
            }
        }

        return start + (max + 1).ToString(CultureInfo.InvariantCulture).PadLeft(digits, '0');
    }
}
