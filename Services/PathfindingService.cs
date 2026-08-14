using Microsoft.AspNetCore.WebUtilities;
using RoutingAlgorithm3D.Models;
using RoutingAlgorithm3D.Models.Box;
using System.Linq;

namespace RoutingAlgorithm3D.Services
{
    public class PathfindingService
    {
        private readonly Box[] _request;

        public PathfindingService(Box[] request)
        {
            _request = request;
        }

        public string Calculate()
        {

            Box? box_a = _request.FirstOrDefault(x => x.point_A == true);
            Box? box_b = _request.FirstOrDefault(x => x.point_B == true);

            if (box_a == null || box_b == null )
                return "Fehler: Start/Ende nicht gefunden";
            if (box_a.point_A == true && box_a.point_B == true || box_b.point_A == true && box_b.point_B == true)
                return "Fehler: Positzion von Start/Ende sind Identisch";

            Box[] neighbors_A = FindNeighbors(box_a);

            // Each path starts as [a, neighbor]
            List<Box[]> struktur = [..neighbors_A.Select<Box, Box[]>(n => [box_a, n])];

            List<Box[]> newStruktur = [];

            bool isSolved = false;

            Box[] result = [];
            
            List<Box> visited = [box_a, ..neighbors_A];

            while (!isSolved)
            {
                newStruktur = [];
                foreach (var inneresArray in struktur)
                {

                    var letztes = inneresArray[^1];
                    if (letztes.point_B)
                    {
                        isSolved = true;
                        result = inneresArray;
                        break;
                    }
                    else
                    {
                        Box[] new_neighbors = FindNeighbors(letztes);
                        List<Box> new_neighbors_2 = [];
                        
                        

                        foreach(var naibor in new_neighbors)
                        {
                            if (!visited.Contains(naibor))
                            {
                                new_neighbors_2.Add(naibor);
                                visited.Add(naibor);
                            }
                        }
                        
                        foreach (var neighbor in new_neighbors_2)
                        {
                            newStruktur.Add([..inneresArray, neighbor]);
                        }
                            
                    }

                }
                if (isSolved)
                    break;

                if (newStruktur.Count > 0){
                    struktur = newStruktur;
                }
                else
                {
                    return System.Text.Json.JsonSerializer.Serialize("No way is Posible");
                }
                
            }
  
            return System.Text.Json.JsonSerializer.Serialize(result);

        }

        private Box[] FindNeighbors(Box box)
        {

            List<Box> result = new List<Box>();

            Box? right_box = _request.FirstOrDefault(b =>
                b.X == box.X + 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? left_box = _request.FirstOrDefault(b =>
                b.X == box.X - 1 &&
                b.Y == box.Y &&
                b.Z == box.Z);

            Box? forward_box = _request.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y + 1 &&
                b.Z == box.Z);

            Box? backward_box = _request.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y - 1 &&
                b.Z == box.Z);

            Box? top_box = _request.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z + 1);

            Box? bottom_box = _request.FirstOrDefault(b =>
                b.X == box.X &&
                b.Y == box.Y &&
                b.Z == box.Z - 1);

            if (right_box != null && box.right && wallOpen(right_box, "left")) result.Add(right_box);
            if (left_box != null && box.left && wallOpen(left_box, "right")) result.Add(left_box);
            if (forward_box != null && box.forward && wallOpen(forward_box, "backward")) result.Add(forward_box);
            if (backward_box != null && box.backward && wallOpen(backward_box, "forward")) result.Add(backward_box);
            if (top_box != null && box.top && wallOpen(top_box, "bottom")) result.Add(top_box);
            if (bottom_box != null && box.bottom && wallOpen(bottom_box, "top")) result.Add(bottom_box);

            return result.ToArray();
        }

        private bool wallOpen(Box box, string direction)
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
                if (box.top) {result = true; }
            }
            if (direction == "bottom")
            {
                if (box.bottom) {result = true; }
            }
            if (direction == "backward")
            {
                if (box.backward) {result = true; }
            }
            if (direction == "forward")
            {
                if (box.forward) {result = true; }
            }

            return result;
        }
    }
}