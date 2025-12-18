using Microsoft.Data.SqlClient;

string connectionString =
@"Data Source=DESKTOP-0P51PVB\SQLEXPRESS;
  Initial Catalog=BE303Db;
  Integrated Security=True;
  TrustServerCertificate=True;";

// INSERT 
void AddEmployee(string fullName, int salary)
{
    using SqlConnection conn = new SqlConnection(connectionString);
    string query = "INSERT INTO Employees (FullName, Salary) VALUES (@fullName, @salary)";
    SqlCommand cmd = new SqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@fullName", fullName);
    cmd.Parameters.AddWithValue("@salary", salary);

    conn.Open();
    cmd.ExecuteNonQuery();
    Console.WriteLine("Employee added");
}

//  SELECT ALL 
void GetAllEmployees()
{
    using SqlConnection conn = new SqlConnection(connectionString);
    string query = "SELECT * FROM Employees";
    SqlCommand cmd = new SqlCommand(query, conn);

    conn.Open();
    SqlDataReader reader = cmd.ExecuteReader();

    Console.WriteLine("\n--- EMPLOYEES ---");

    while (reader.Read())
    {
        Console.WriteLine(
            $"Id: {reader["Id"]} | Name: {reader["FullName"]} | Salary: {reader["Salary"]}");
    }
}

//  SELECT BY ID 
void GetEmployeeById(int id)
{
    using SqlConnection conn = new SqlConnection(connectionString);
    string query = "SELECT * FROM Employees WHERE Id=@id";
    SqlCommand cmd = new SqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", id);

    conn.Open();
    SqlDataReader reader = cmd.ExecuteReader();

    if (reader.Read())
    {
        Console.WriteLine(
            $"Found → Id: {reader["Id"]}, Name: {reader["FullName"]}, Salary: {reader["Salary"]}");
    }
    else
    {
        Console.WriteLine("Employee not found");
    }
}

//  UPDATE 
void UpdateEmployee(int id, string fullName, int salary)
{
    using SqlConnection conn = new SqlConnection(connectionString);
    string query = "UPDATE Employees SET FullName=@fullName, Salary=@salary WHERE Id=@id";
    SqlCommand cmd = new SqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@fullName", fullName);
    cmd.Parameters.AddWithValue("@salary", salary);

    conn.Open();
    cmd.ExecuteNonQuery();
    Console.WriteLine("Employee updated");
}

//  DELETE 
void DeleteEmployee(int id)
{
    using SqlConnection conn = new SqlConnection(connectionString);
    string query = "DELETE FROM Employees WHERE Id=@id";
    SqlCommand cmd = new SqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", id);

    conn.Open();
    cmd.ExecuteNonQuery();
    Console.WriteLine("Employee deleted");
}

//  METHOD CALLS 

// INSERT
AddEmployee("Anar", 3000);
AddEmployee("Kamran", 2500);
AddEmployee("Elvin", 2800);

// SELECT ALL
GetAllEmployees();

// SELECT BY ID
GetEmployeeById(1);

// UPDATE
UpdateEmployee(1, "Anar Updated", 3500);

// DELETE
DeleteEmployee(2);

// FINAL SELECT
GetAllEmployees();

Console.WriteLine("\nFINISHED");
Console.ReadLine();
