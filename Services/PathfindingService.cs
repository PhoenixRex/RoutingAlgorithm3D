using System.Collections;
using Microsoft.Extensions.ObjectPool;
using RoutingAlgorithm3D.Models;
using RoutingAlgorithm3D.Models.Box;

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
            
            List<PathRequest> pathRequests = oppenpath(neighbors_A);

            return System.Text.Json.JsonSerializer.Serialize(neighbors_A);
        }

        private Boxes FindNeighbors(Box box)
        {
            Boxes result = new();

            Box? right = _request.boxes.FirstOrDefault(b =>
                b.X == box.X + 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? left = _request.boxes.FirstOrDefault(b =>
                b.X == box.X - 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? forward = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y + 1 &&
                b.Z == box.Z);

            Box? backward = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y - 1 &&
                b.Z == box.Z);

            Box? top = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z + 1);

            Box? bottom = _request.boxes.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z - 1);


            if (right != null && box.right && wallOpen(right, "left")) result.AddBox(right);
            if (left != null && box.left && wallOpen(left, "right")) result.AddBox(left);
            if (forward != null && box.forward && wallOpen(forward, "backward")) result.AddBox(forward);
            if (backward != null && box.backward && wallOpen(backward, "forward")) result.AddBox(backward);
            if (top != null && box.top && wallOpen(top, "bottom")) result.AddBox(top);
            if (bottom != null && box.bottom && wallOpen(bottom, "top")) result.AddBox(bottom);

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