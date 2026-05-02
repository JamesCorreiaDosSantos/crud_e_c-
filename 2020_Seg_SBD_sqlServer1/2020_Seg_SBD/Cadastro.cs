using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Security.Principal;

namespace _2020_Seg_SBD
{
    class Cadastro
    {
        // Propriedades (campos da classe):
        public int PessoaId { get; set; }
        public string PessoaNome { get; set; }
        public string PessoaCpf { get; set; }
        public string PessoaEmail { get; set; }
        public DateTime PessoaDataNascimento { get; set; }
        public string PessoaTelefone { get; set; }

        // String de conexção com BD:
        //readonly string strConexao = @"Data Source=DESKTOP-7EI6VS0\AAS_DELLI7;Initial Catalog=SGDB_AAS_Uni9;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        // readonly string strConexao = @"Data Source=VP-LAB07-32\SQLEXPRESS;Initial Catalog=SGDB_AAS_Uni9;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        readonly string strConexao = @"Data Source=DESKTOP-1HHMDKR\SQLEXPRESS;Initial Catalog=MEU_BANCO3;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        // Instruções SQL:
        private const string strINSERT = "INSERT INTO tb_Cliente (Nome, Cpf, Email, DataNascimento, Celular) " +
                    "VALUES( @Nome, @Cpf, @Email, @DataNascimento, @Celular); ";

        private const string strSELECT = "SELECT * FROM tb_Cliente; ";

        private const string strDELETE = "DELETE FROM tb_Cliente WHERE ID = @ID";

        public const string strUPDATE = "UPDATE tb_Cliente SET Nome = @Nome, Cpf = @Cpf, Email = @Email, DataNascimento = @DataNascimento, Celular = @Celular WHERE ID=@ID ";

        public Cadastro()
        {
            
            using (SqlConnection oConn = new SqlConnection(strConexao))
            {
                string sSQL = " IF OBJECT_ID(N'dbo.tb_Cliente', N'U') IS NULL   " +
                                "   CREATE TABLE dbo.tb_Cliente(                " +
                                "       ID      int identity primary key,       " +
                                "       Nome    varchar(30),                    " +
                                "       Cpf    varchar(20),                    " +
                                "       Email    varchar(100),                    " +
                                "       DataNascimento   date,             " +
                                "       Celular varchar(20)                     " +
                                "   )";
                oConn.Open();
                using (SqlCommand oCmd = new SqlCommand(sSQL, oConn))
                {
                    oCmd.ExecuteNonQuery();
                    oConn.Close();

                }
            }
            
        }


        public void ResetarBaseDados()
        {
            using (SqlConnection oConn = new SqlConnection(strConexao))
            {
                string sSQL = " IF OBJECT_ID(N'dbo.tb_Cliente', N'U') IS NOT NULL   " +
                                "   DROP TABLE dbo.tb_Cliente ";
                oConn.Open();
                using (SqlCommand oCmd = new SqlCommand(sSQL, oConn))
                {
                    oCmd.ExecuteNonQuery();
                    oConn.Close();

                }
            }
        }

        public void Gravar(int ID)
        {
            using (SqlConnection oConn = new SqlConnection(strConexao))
            {
                using (SqlCommand oCmd = new SqlCommand(((ID == 0) ? strINSERT : strUPDATE), oConn))
                {
                    oCmd.Parameters.AddWithValue("@Nome", PessoaNome);
                    oCmd.Parameters.AddWithValue("@Cpf", PessoaCpf);
                    oCmd.Parameters.AddWithValue("@Email", PessoaEmail);
                    oCmd.Parameters.AddWithValue("@DataNascimento", PessoaDataNascimento);
                    oCmd.Parameters.AddWithValue("@Celular", PessoaTelefone);

                    if (ID != 0) {
                        oCmd.Parameters.AddWithValue("@ID", ID);
                    }
                    oConn.Open();
                    oCmd.ExecuteNonQuery();
                    oConn.Close();

                }
            }
        }

        public DataTable Listar()
        {

            DataTable dtRet = new DataTable();
            
            using (SqlConnection oConnection = new SqlConnection(strConexao))
            {
                using (SqlCommand oCommand = new SqlCommand(strSELECT, oConnection))
                {
                    SqlDataAdapter da = new SqlDataAdapter(oCommand);

                    oConnection.Open();
                    da.Fill(dtRet);
                    oConnection.Close();
                }
            }
            return dtRet;
        }

        public void Excluir(int nID)
        {
            using (SqlConnection oConnection = new SqlConnection(strConexao))
            {
                using (SqlCommand oCommand = new SqlCommand(strDELETE, oConnection))
                {
                    oCommand.Parameters.AddWithValue("@ID", nID);

                    oConnection.Open();
                    oCommand.ExecuteNonQuery();
                    oConnection.Close();
                }
            }

        }


    }
}
