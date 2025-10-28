using Npgsql;
using System;
using System.Collections.Generic;
using TestProject.Model;

namespace TestProject.Database
{
    class QuotationRepository
    {
        private NpgsqlConnection Connection;

        public QuotationRepository()
        {
            string IP = "localhost";
            string DB = "testdb";
            Connection = new NpgsqlConnection($"Server={IP};Port=5432;User Id=postgres;Password=123456;Database={DB}");
        }

        public bool InsertQuotation(QuotationData quotation)
        {
            try
            {
                Connection.Open();

                string query = @"INSERT INTO quotations 
                        (quotation_id, date_time, supplier_name, supplier_id, supplier_attn, product_type, packing_type, valid_date_time)
                        VALUES (@QuotationID, @DateTime, @SupplierName, @SupplierID, @SupplierAttn, @ProductType, @PackingType, @ValidDateTime)";

                using (var cmd = new NpgsqlCommand(query, Connection))
                {
                    cmd.Parameters.AddWithValue("QuotationID", quotation.QuotationID ?? "");
                    cmd.Parameters.AddWithValue("DateTime", quotation.DateTime);
                    cmd.Parameters.AddWithValue("SupplierName", quotation.SupplierName ?? "");
                    cmd.Parameters.AddWithValue("SupplierID", quotation.SupplierID ?? "");
                    cmd.Parameters.AddWithValue("SupplierAttn", quotation.SupplierAttn ?? "");
                    cmd.Parameters.AddWithValue("ProductType", quotation.ProductType.ToString());
                    cmd.Parameters.AddWithValue("PackingType", quotation.PackingType.ToString());
                    cmd.Parameters.AddWithValue("ValidDateTime", quotation.ValidDateTime);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error inserting quotation: {ex.Message}");
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        internal bool UpdateQuotation(QuotationData quotation)
        {
            try
            {
                Connection.Open();

                string query = @"UPDATE quotations SET 
                            date_time = @DateTime, 
                            supplier_name = @SupplierName, 
                            supplier_id = @SupplierID, 
                            supplier_attn = @SupplierAttn, 
                            product_type = @ProductType, 
                            packing_type = @PackingType, 
                            valid_date_time = @ValidDateTime
                         WHERE quotation_id = @QuotationID";

                using (var cmd = new NpgsqlCommand(query, Connection))
                {
                    cmd.Parameters.AddWithValue("QuotationID", quotation.QuotationID ?? "");
                    cmd.Parameters.AddWithValue("DateTime", quotation.DateTime);
                    cmd.Parameters.AddWithValue("SupplierName", quotation.SupplierName ?? "");
                    cmd.Parameters.AddWithValue("SupplierID", quotation.SupplierID ?? "");
                    cmd.Parameters.AddWithValue("SupplierAttn", quotation.SupplierAttn ?? "");
                    cmd.Parameters.AddWithValue("ProductType", quotation.ProductType.ToString());
                    cmd.Parameters.AddWithValue("PackingType", quotation.PackingType.ToString());
                    cmd.Parameters.AddWithValue("ValidDateTime", quotation.ValidDateTime);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating quotation: {ex.Message}");
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        internal bool DeleteQuotation(string? quotationID)
        {
            try
            {
                Connection.Open();
                string query = "DELETE FROM quotations WHERE quotation_id = @QuotationID";
                using (var cmd = new NpgsqlCommand(query, Connection))
                {
                    cmd.Parameters.AddWithValue("QuotationID", quotationID ?? "");
                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting quotation: {ex.Message}");
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool QuotationExists(string quotationID)
        {
            if (string.IsNullOrEmpty(quotationID)) return false;

            try
            {
                Connection.Open();
                string query = "SELECT COUNT(1) FROM quotations WHERE quotation_id = @QuotationID";
                using var cmd = new NpgsqlCommand(query, Connection);
                cmd.Parameters.AddWithValue("QuotationID", quotationID);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            finally
            {
                Connection.Close();
            }
        }

        internal IEnumerable<QuotationData> GetAllQuotations()
        {
            var quotations = new List<QuotationData>();

            try
            {
                Connection.Open();

                string query = @"SELECT quotation_id, date_time, supplier_name, supplier_id, supplier_attn, 
                         product_type, packing_type, valid_date_time 
                         FROM quotations";

                using (var cmd = new NpgsqlCommand(query, Connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var quotation = new QuotationData
                        {
                            QuotationID = reader["quotation_id"].ToString(),
                            DateTime = Convert.ToDateTime(reader["date_time"]),
                            SupplierName = reader["supplier_name"].ToString(),
                            SupplierID = reader["supplier_id"].ToString(),
                            SupplierAttn = reader["supplier_attn"].ToString(),
                            ValidDateTime = Convert.ToDateTime(reader["valid_date_time"])
                        };

                        
                        string productTypeStr = reader["product_type"].ToString();
                        string packingTypeStr = reader["packing_type"].ToString();

                        if (Enum.TryParse<EProductType>(productTypeStr, out var parsedProductType))
                            quotation.ProductType = parsedProductType;
                        else
                            quotation.ProductType = default; 

                        if (Enum.TryParse<EPackingType>(packingTypeStr, out var parsedPackingType))
                            quotation.PackingType = parsedPackingType;
                        else
                            quotation.PackingType = default;

                        quotations.Add(quotation);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching quotations: {ex.Message}");
            }
            finally
            {
                Connection.Close();
            }

            return quotations;
        }

    }

}
