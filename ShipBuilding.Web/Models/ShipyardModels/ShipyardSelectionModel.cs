using Common.Types;

namespace ShipBuilding.Web.Models.ShipyardModels
{
    public class ShipyardsSortingInfo
    {
        public SortingOrder NameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder CountryNameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder YearOfFoundedOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder NumberOfDocksOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder CapacityPerYearOrder { get; set; } = SortingOrder.Ascending;
    }

    public class ShipyardSelectionModel
    {
        public ShipyardSelectionModel(ShipyardsFilter filter, ShipyardsSortingInfo sortingInfo,
            IEnumerable<ShipyardBrowsingModel> data, string? sortFieldName)
        {
            Filter = filter;
            SortingInfo = sortingInfo;
            ApplyFilter(data);
            ApplySorting(sortFieldName);
        }

        public ShipyardsFilter Filter { get; }
        public ShipyardsSortingInfo SortingInfo { get; }
        public IEnumerable<ShipyardBrowsingModel> FilteredData { get; private set; } = [];

        private void ApplyFilter(IEnumerable<ShipyardBrowsingModel> data)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Name))
                data = data.Where(e => e.Name?.Contains(Filter.Name.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.CountryName))
                data = data.Where(e => e.CountryName?.Contains(Filter.CountryName.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (Filter.YearOfFoundedFrom.HasValue)
                data = data.Where(e => e.YearOfFounded >= Filter.YearOfFoundedFrom.Value);
            if (Filter.YearOfFoundedTo.HasValue)
                data = data.Where(e => e.YearOfFounded <= Filter.YearOfFoundedTo.Value);

            FilteredData = data.OrderBy(e => e.Name);
        }

        private void ApplySorting(string? sortFieldName)
        {
            switch (sortFieldName)
            {
                case nameof(ShipyardBrowsingModel.Name):
                    SortingInfo.NameOrder = Sort(e => e.Name, SortingInfo.NameOrder);
                    break;
                case nameof(ShipyardBrowsingModel.CountryName):
                    SortingInfo.CountryNameOrder = Sort(e => e.CountryName, SortingInfo.CountryNameOrder);
                    break;
                case nameof(ShipyardBrowsingModel.YearOfFounded):
                    SortingInfo.YearOfFoundedOrder = Sort(e => e.YearOfFounded, SortingInfo.YearOfFoundedOrder);
                    break;
                case nameof(ShipyardBrowsingModel.NumberOfDocks):
                    SortingInfo.NumberOfDocksOrder = Sort(e => e.NumberOfDocks, SortingInfo.NumberOfDocksOrder);
                    break;
                case nameof(ShipyardBrowsingModel.CapacityPerYear):
                    SortingInfo.CapacityPerYearOrder = Sort(e => e.CapacityPerYear, SortingInfo.CapacityPerYearOrder);
                    break;
            }
        }

        // Сортує в заданому порядку і повертає порядок для наступного натискання на заголовок
        private SortingOrder Sort<TKey>(Func<ShipyardBrowsingModel, TKey> key, SortingOrder order)
        {
            if (order == SortingOrder.Ascending)
            {
                FilteredData = FilteredData.OrderBy(key);
                return SortingOrder.Descending;
            }
            FilteredData = FilteredData.OrderByDescending(key);
            return SortingOrder.Ascending;
        }
    }
}
