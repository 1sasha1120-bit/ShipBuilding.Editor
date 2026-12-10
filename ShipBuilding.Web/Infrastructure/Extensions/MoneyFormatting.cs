using System.Globalization;
using static ShipBuilding.Web.Resources.WebTexts;

namespace ShipBuilding.Web.Infrastructure.Extensions
{
    public static class MoneyFormatting
    {
        private static readonly CultureInfo MoneyCulture = CultureInfo.GetCultureInfo("en-US");

        public static string ToMoney(this decimal value) =>
            value.ToString("C0", MoneyCulture);

        public static string ToMoney(this decimal? value) =>
            value.HasValue ? value.Value.ToMoney() : EmptyValue;
    }
}
