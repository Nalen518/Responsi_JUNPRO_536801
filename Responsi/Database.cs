using System.Data;
using Npgsql;


namespace Responsi
{
    internal class Database
    {
       
        private readonly string connString =
            "Host=localhost;Port=3000;Username=postgres;Password=YOUR_PASSWORD;Database=Praktikum";


        private DataTable Query(string sql, params (string Name, object Value)[] args)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var (name, value) in args)
                cmd.Parameters.AddWithValue(name, value);
            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }


        public DataTable GetDevelopers() => Query("select * from select_developer()");


        public DataTable GetProjects() =>
            Query("select id_project, project_name from project order by id_project");


        public void Insert(int project, Developer d) =>
            Query("select insert_developer(@project, @name, @status, @features, @bugs)",
                ("project", project), ("name", d.Name), ("status", d.ContractStatus),
                ("features", d.FeaturesCompleted), ("bugs", d.BugCount));


        public void Update(int id, int project, Developer d) =>
            Query("select update_developer(@id, @project, @name, @status, @features, @bugs)",
                ("id", id), ("project", project), ("name", d.Name), ("status", d.ContractStatus),
                ("features", d.FeaturesCompleted), ("bugs", d.BugCount));


        public void Delete(int id) => Query("select delete_developer(@id)", ("id", id));
    }
}
