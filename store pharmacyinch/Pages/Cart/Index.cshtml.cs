using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using store_pharmacyinch.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;

namespace store_pharmacyinch.Pages.Cart
{
    public class IndexModel : PageModel
    {
<<<<<<< HEAD
        public List<Order> Orders { get; set; } = new();
        public Dictionary<int, Product> ProductDetails { get; set; } = new();

        private string conn = "Data Source=LEGION\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet()
        {
            LoadUserOrders();
=======
        public List<Cart> Carts { get; set; } = new();
        public Dictionary<int, Product> ProductDetails { get; set; } = new();

        private string conn = "Data Source=DESKTOP-PQ9PVQK\\SQLEXPRESS;Initial Catalog=PharmacyStore;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet()
        {
            LoadUserCarts();
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
        }

        public IActionResult OnPostAddToCart(int productId, int quantity)
        {
            int userId = GetCurrentUserId();
            if (userId == 0) return RedirectToPage("/Login");

            using (var con = new SqlConnection(conn))
            {
                con.Open();

                decimal price = 0;
                string sqlPrice = "SELECT Price FROM Products WHERE Id=@pid";
                using (var cmd = new SqlCommand(sqlPrice, con))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                        price = (decimal)result;
                    else
                        return BadRequest("Produit introuvable");
                }

                decimal total = price * quantity;

                string sqlInsert = @"
<<<<<<< HEAD
                    INSERT INTO Orders(UserId, ProductId, Quantity, Total, Status, CreatedAt)
=======
                    INSERT INTO Carts(UserId, ProductId, Quantity, Total, Status, CreatedAt)
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                    VALUES (@userId, @pid, @qty, @total, 'Pending', GETDATE())";

                using (var cmd = new SqlCommand(sqlInsert, con))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDeleteFromCart(int id)
<<<<<<< HEAD
        {
            // 1. Vérifier si l'utilisateur est connecté
            int userId = GetCurrentUserId();
            if (userId == 0) return RedirectToPage("/Login");

            using (var con = new SqlConnection(conn))
            {
                con.Open();

                // 2. Requête SQL pour supprimer
                // IMPORTANT : On ajoute "AND UserId = @userId" pour la sécurité.
                // Cela empêche un utilisateur de supprimer le panier d'un autre via l'URL.
                string sqlDelete = "DELETE FROM Orders WHERE Id = @id AND UserId = @userId";

                using (var cmd = new SqlCommand(sqlDelete, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    cmd.ExecuteNonQuery();
                }
            }

            // 3. Recharger la page pour voir le panier mis à jour
            return RedirectToPage();
        }
        public IActionResult OnPostUpdateQuantityAjax([FromBody] UpdateRequest data)
        {
            int userId = GetCurrentUserId();
            if (userId == 0) return new JsonResult(new { success = false, message = "Non connecté" });

            decimal newItemTotal = 0;
            decimal newCartTotal = 0;
            int newQty = 0;

            using (var con = new SqlConnection(conn))
            {
                con.Open();

                // 1. Récupérer Prix et Quantité actuelle
                // On joint avec Products pour être sûr du prix unitaire
                string sqlGet = @"
            SELECT o.Quantity, p.Price 
            FROM Orders o
            JOIN Products p ON o.ProductId = p.Id
            WHERE o.Id = @id AND o.UserId = @userId";

                decimal price = 0;
                int currentQty = 0;

                using (var cmd = new SqlCommand(sqlGet, con))
                {
                    cmd.Parameters.AddWithValue("@id", data.Id);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            currentQty = (int)reader["Quantity"];
                            price = (decimal)reader["Price"];
                        }
                        else return new JsonResult(new { success = false });
                    }
                }

                // 2. Calculer nouvelles valeurs
                newQty = currentQty + data.Change;
                if (newQty < 1) newQty = 1; // Pas de zéro ou négatif
                newItemTotal = newQty * price;

                // 3. Update la ligne
                string sqlUpdate = "UPDATE Orders SET Quantity = @qty, Total = @total WHERE Id = @id";
                using (var cmd = new SqlCommand(sqlUpdate, con))
                {
                    cmd.Parameters.AddWithValue("@qty", newQty);
                    cmd.Parameters.AddWithValue("@total", newItemTotal);
                    cmd.Parameters.AddWithValue("@id", data.Id);
                    cmd.ExecuteNonQuery();
                }

                // 4. Recalculer le TOTAL DU PANIER (pour le résumé à droite)
                string sqlSum = "SELECT SUM(Total) FROM Orders WHERE UserId = @userId";
                using (var cmd = new SqlCommand(sqlSum, con))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    var result = cmd.ExecuteScalar();
                    newCartTotal = (result != DBNull.Value) ? (decimal)result : 0;
                }
            }

            // 5. Renvoyer les chiffres au JavaScript
            return new JsonResult(new
            {
                success = true,
                newQty = newQty,
                itemTotal = newItemTotal.ToString("N2") + " MAD",
                cartTotal = newCartTotal.ToString("N2") + " MAD"
            });
        }

        // Petite classe pour recevoir les données JSON
        public class UpdateRequest
        {
            public int Id { get; set; }
            public int Change { get; set; }
        }
        private void LoadUserOrders()
        {
            Orders.Clear();
=======
{
    // 1. Vérifier si l'utilisateur est connecté
    int userId = GetCurrentUserId();
    if (userId == 0) return RedirectToPage("/Login");

    using (var con = new SqlConnection(conn))
    {
        con.Open();
        
        // 2. Requête SQL pour supprimer
        // IMPORTANT : On ajoute "AND UserId = @userId" pour la sécurité.
        // Cela empêche un utilisateur de supprimer le panier d'un autre via l'URL.
        string sqlDelete = "DELETE FROM Carts WHERE Id = @id AND UserId = @userId";

        using (var cmd = new SqlCommand(sqlDelete, con))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@userId", userId);
            
            cmd.ExecuteNonQuery();
        }
    }

    // 3. Recharger la page pour voir le panier mis à jour
    return RedirectToPage();
}

public IActionResult OnPostUpdateQuantityAjax([FromBody] UpdateRequest data)
{
    int userId = GetCurrentUserId();
    if (userId == 0) return new JsonResult(new { success = false, message = "Non connecté" });

    decimal newItemTotal = 0;
    decimal newCartTotal = 0;
    int newQty = 0;

    using (var con = new SqlConnection(conn))
    {
        con.Open();

        // 1. Récupérer Prix et Quantité actuelle
        // On joint avec Products pour être sûr du prix unitaire
        string sqlGet = @"
            SELECT o.Quantity, p.Price 
            FROM Carts o
            JOIN Products p ON o.ProductId = p.Id
            WHERE o.Id = @id AND o.UserId = @userId";

        decimal price = 0;
        int currentQty = 0;

        using (var cmd = new SqlCommand(sqlGet, con))
        {
            cmd.Parameters.AddWithValue("@id", data.Id);
            cmd.Parameters.AddWithValue("@userId", userId);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    currentQty = (int)reader["Quantity"];
                    price = (decimal)reader["Price"];
                }
                else return new JsonResult(new { success = false });
            }
        }

        // 2. Calculer nouvelles valeurs
        newQty = currentQty + data.Change;
        if (newQty < 1) newQty = 1; // Pas de zéro ou négatif
        newItemTotal = newQty * price;

        // 3. Update la ligne
        string sqlUpdate = "UPDATE Carts SET Quantity = @qty, Total = @total WHERE Id = @id";
        using (var cmd = new SqlCommand(sqlUpdate, con))
        {
            cmd.Parameters.AddWithValue("@qty", newQty);
            cmd.Parameters.AddWithValue("@total", newItemTotal);
            cmd.Parameters.AddWithValue("@id", data.Id);
            cmd.ExecuteNonQuery();
        }

        // 4. Recalculer le TOTAL DU PANIER (pour le résumé à droite)
        string sqlSum = "SELECT SUM(Total) FROM Carts WHERE UserId = @userId";
        using (var cmd = new SqlCommand(sqlSum, con))
        {
            cmd.Parameters.AddWithValue("@userId", userId);
            var result = cmd.ExecuteScalar();
            newCartTotal = (result != DBNull.Value) ? (decimal)result : 0;
        }
    }

    // 5. Renvoyer les chiffres au JavaScript
    return new JsonResult(new { 
        success = true, 
        newQty = newQty, 
        itemTotal = newItemTotal.ToString("N2") + " MAD", 
        cartTotal = newCartTotal.ToString("N2") + " MAD" 
    });
}

// Petite classe pour recevoir les données JSON
public class UpdateRequest
{
    public int Id { get; set; }
    public int Change { get; set; }
}

        private void LoadUserCarts()
        {
            Carts.Clear();
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
            ProductDetails.Clear();

            int userId = GetCurrentUserId();
            if (userId == 0) return;

            using (var con = new SqlConnection(conn))
            {
                con.Open();

<<<<<<< HEAD
                string sqlOrders = "SELECT * FROM Orders WHERE UserId=@userId ORDER BY CreatedAt DESC";
                using (var cmd = new SqlCommand(sqlOrders, con))
=======
                string sqlCarts = "SELECT * FROM Carts WHERE UserId=@userId Cart BY CreatedAt DESC";
                using (var cmd = new SqlCommand(sqlCarts, con))
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
<<<<<<< HEAD
                            Orders.Add(new Order
=======
                            Carts.Add(new Cart
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                            {
                                Id = (int)reader["Id"],
                                UserId = (int)reader["UserId"],
                                ProductId = (int)reader["ProductId"],
                                Quantity = (int)reader["Quantity"],
                                Total = (decimal)reader["Total"],
                                Status = reader["Status"].ToString(),
                                CreatedAt = (DateTime)reader["CreatedAt"]
                            });
                        }
                    }
                }

<<<<<<< HEAD
                foreach (var order in Orders)
=======
                foreach (var Cart in Carts)
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                {
                    string sqlProduct = "SELECT Id, Name, Price, ImagePath FROM Products WHERE Id=@pid";
                    using (var cmd = new SqlCommand(sqlProduct, con))
                    {
<<<<<<< HEAD
                        cmd.Parameters.AddWithValue("@pid", order.ProductId);
=======
                        cmd.Parameters.AddWithValue("@pid", Cart.ProductId);
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
<<<<<<< HEAD
                                ProductDetails[order.Id] = new Product
=======
                                ProductDetails[Cart.Id] = new Product
>>>>>>> 0133324b3d0c8ca97210f442c98d9b216e6d8b19
                                {
                                    Id = (int)reader["Id"],
                                    Name = reader["Name"].ToString(),
                                    Price = (decimal)reader["Price"],
                                    ImagePath = reader["ImagePath"].ToString()
                                };
                            }
                        }
                    }
                }
            }
        }

        private int GetCurrentUserId()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                    return userId;
            }
            return 0;
        }
    }
}
