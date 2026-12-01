using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Web.Models.TypeOfShipModels;

namespace ShipBuilding.Web.Infrastructure
{
    public static class TreeBuilder
    {
        public static List<TypeOfShipBrowsingModel> BuildTree(IEnumerable<TypeOfShip> all, IMapper mapper)
        {
            var list = all.ToList();
            var roots = new List<TypeOfShipBrowsingModel>();
            BuildTreeRecursive(list, mapper, roots, null, 0, new HashSet<int>());
            return roots;
        }

        private static void BuildTreeRecursive(
            List<TypeOfShip> all,
            IMapper mapper,
            List<TypeOfShipBrowsingModel> target,
            int? parentId,
            int depth,
            HashSet<int> visited)
        {
            var children = all
                .Where(e => parentId == null ? e.Parent == null : e.Parent?.Id == parentId)
                .OrderBy(e => e.Name);

            foreach (var node in children)
            {
                if (!visited.Add(node.Id)) continue;

                var model = mapper.Map<TypeOfShipBrowsingModel>(node);
                model.Depth = depth;
                BuildTreeRecursive(all, mapper, model.Children, node.Id, depth + 1, visited);
                target.Add(model);
            }
        }

        public static List<TypeOfShipBrowsingModel> BuildFlatList(IEnumerable<TypeOfShip> all, IMapper mapper)
        {
            var list = all.ToList();
            var result = new List<TypeOfShipBrowsingModel>();
            BuildFlatRecursive(list, mapper, result, null, 0);
            return result;
        }

        private static void BuildFlatRecursive(
            List<TypeOfShip> all,
            IMapper mapper,
            List<TypeOfShipBrowsingModel> result,
            int? parentId,
            int depth)
        {
            var children = all
                .Where(e => depth == 0 ? e.Parent == null : e.Parent?.Id == parentId)
                .OrderBy(e => e.Name);

            foreach (var node in children)
            {
                var model = mapper.Map<TypeOfShipBrowsingModel>(node);
                model.Depth = depth;
                result.Add(model);
                BuildFlatRecursive(all, mapper, result, node.Id, depth + 1);
            }
        }
    }
}
