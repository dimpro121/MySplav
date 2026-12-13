using Domain.Models.Routes;
using Domain.PGModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Routes
{
    public class RouteModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int UserId { get; set; }

        public string Country { get; set; }

        public string Region { get; set; }

        public bool IsPublic { get; set; }

        public string PreviewImg { get; set; }

        public List<WaterModel> Waters { get; set; }

        public RouteModel() { }

        public RouteModel(Route route)
        {
            Id = route.Id;
            Name = route.Name;
            Description = route.Description;
            UserId = route.UserId;
            Country = route.Country;
            Region = route.Region;
            IsPublic = route.IsPublic;
            PreviewImg = route.PreviewImg;

            Waters = route.Water.Select(i => new WaterModel(i)).ToList();
        }
    }
}
