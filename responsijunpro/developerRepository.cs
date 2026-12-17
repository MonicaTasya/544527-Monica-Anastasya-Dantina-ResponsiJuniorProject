using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using System;
using System.Windows.Forms;
using System.Data;

namespace responsijunpro
{
    public abstract class AbstractRepository
    {
        protected string connString = "Host=localhost;Username=postgres;Password=informatika;Database=responsijp";
        protected NpgsqlConnection conn;
        public abstract void LoadData(DataTable dt);
        public abstract void Insert(developer dev);
        public abstract void Update(developer dev);
        public abstract void Delete(string id_dev);
    }

    public class developerRepository : AbstractRepository
    {
        public override void LoadData(DataTable dt)
        {
            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                string sql= "SELECT * FROM f_select_developer()";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Clear();
                dt.Load(rd);
                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public override void Insert(developer dev)
        {
            try {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                string sql="INSERT INTO developer (id_dev, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES (@id_dev, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                
                    cmd.Parameters.AddWithValue("@id_dev", dev.id_dev);
                    cmd.Parameters.AddWithValue("@nama_dev", dev.nama_dev);
                    cmd.Parameters.AddWithValue("@status_kontrak", dev.status_kontrak);
                    cmd.Parameters.AddWithValue("@fitur_selesai", dev.fitur_selesai);
                    cmd.Parameters.AddWithValue("@jumlah_bug", dev.jumlah_bug);
                    cmd.ExecuteNonQuery();

                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil ditambahkan.");
                    conn.Close();
                }
                
            };

            
        }
        public override void Update(developer dev)
        {
            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                string sql = "UPDATE developer SET nama_dev=@nama_dev, status_kontrak=@status_kontrak, fitur_selesai=@fitur_selesai, jumlah_bug=@jumlah_bug WHERE id_dev=@id_dev";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_dev", dev.id_dev);
                cmd.Parameters.AddWithValue("@nama_dev", dev.nama_dev);
                cmd.Parameters.AddWithValue("@status_kontrak", dev.status_kontrak);
                cmd.Parameters.AddWithValue("@fitur_selesai", dev.fitur_selesai);
                cmd.Parameters.AddWithValue("@jumlah_bug", dev.jumlah_bug);
                cmd.ExecuteNonQuery();

                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil diubah.");
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public override void Delete(string id_dev)
        {
            using (conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM developer WHERE id_dev=@id_dev";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_dev", id_dev);
                cmd.ExecuteNonQuery();

                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil dihapus.");
                    conn.Close();
                }
            }
        }
    }
}