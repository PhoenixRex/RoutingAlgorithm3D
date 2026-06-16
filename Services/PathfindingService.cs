using System.Collections;
using Microsoft.Extensions.ObjectPool;
using RoutingAlgorithm3D.Models;
using RoutingAlgorithm3D.Models.Box;
using System.Linq;

namespace RoutingAlgorithm3D.Services
{
    public class PathfindingService
    {
        private readonly Boxes _request;

        public PathfindingService(Boxes request)
        {
            _request = request;
        }

        public string Calculate()
        {

            Box? a = _request.boxes.FirstOrDefault(x => x.point_A == true);
            Box? b = _request.boxes.FirstOrDefault(x => x.point_B == true);

            if (a == null || b == null )
                return "Fehler: Start/Ende nicht gefunden";
            if (a.point_A == true && a.point_B == true || b.point_A == true && b.point_B == true)
                return "Fehler: Positzion von Start/Ende sind Identisch";

            Boxes neighbors_A = FindNeighbors(a);

            Box[][] struktur = neighbors_A.boxes.Chunk(2).ToArray(); // [[Boxes],[Boxes]]



           
            
            List<PathRequest> pathRequests = oppenpath(neighbors_A);

            return System.Text.Json.JsonSerializer.Serialize(neighbors_A);
        }

        private Boxes FindNeighbors(Box box)
        {
            Boxes result = new();

            Box? right_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X + 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? left_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X - 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? forward_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y + 1 &&
                b.Z == box.Z);

            Box? backward_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y - 1 &&
                b.Z == box.Z);

            Box? top_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z + 1);

            Box? bottom_box = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z - 1);


            if (right_box != null && box.right && wallOpen(right_box, "left")) result.AddBox(right_box);
            if (left_box != null && box.left && wallOpen(left_box, "right")) result.AddBox(left_box);
            if (forward_box != null && box.forward && wallOpen(forward_box, "backward")) result.AddBox(forward_box);
            if (backward_box != null && box.backward && wallOpen(backward_box, "forward")) result.AddBox(backward_box);
            if (top_box != null && box.top && wallOpen(top_box, "bottom")) result.AddBox(top_box);
            if (bottom_box != null && box.bottom && wallOpen(bottom_box, "top")) result.AddBox(bottom_box);

            //Returns every Naboring box thats reachable from curent location
            return result;
        }

        private Boolean wallOpen(Box box, String direction)
        {
            bool result = false;
            if (direction == "left")
            {
                if (box.left) {result = true; }
            }
            if (direction == "right")
            {
                if (box.right) {result = true; }
            }
            if (direction == "top")
            {
                if (box.bottom) {result = true; }
            }
            if (direction == "bottom")
            {
                if (box.top) {result = true; }
            }
            if (direction == "backward")
            {
                if (box.forward) {result = true; }
            }
            if (direction == "forward")
            {
                if (box.backward) {result = true; }
            }

            return result;
        }

        private List<PathRequest> oppenpath(Boxes boxes)
        {
            
            
            return new List<PathRequest>();
        }
    }
}