using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace DAL
{
    public class SQLHelper
    {
        private static string conStr = "Data Source=RMS.db";
        //1.封装ExecuteReader数据读取器,逐条读取数据
        public static SQLiteDataReader GetExecuteReader(string sqlStr, params SQLiteParameter[] sqlParameters)
        {
            //建立连接对象
            SQLiteConnection sqlconnection = new SQLiteConnection(conStr);

            sqlconnection.Open();
            //创建命令对象
            using (SQLiteCommand sqlcommand = new SQLiteCommand(sqlStr, sqlconnection))
            {
                sqlcommand.Parameters.AddRange(sqlParameters);

                return sqlcommand.ExecuteReader(CommandBehavior.CloseConnection);
            }

        }

        //2.封装ExcuteNonQuery,对数据的增删改
        public static int GetExecuteNonQuery(string sqlStr, params SQLiteParameter[] sqlParameters)
        {
            SQLiteConnection sqlconnection = new SQLiteConnection(conStr);
            sqlconnection.Open();
            using (SQLiteCommand sqlcommand = new SQLiteCommand(sqlStr, sqlconnection))
            {
                sqlcommand.Parameters.AddRange(sqlParameters);
                return sqlcommand.ExecuteNonQuery();
            }
        }

        //3.封装ExcuteScalar，读取单个数据
        public static object GetExecuteScary(string sqlStr, params SQLiteParameter[] sqlParameters)
        {
            SQLiteConnection sqlconnection = new SQLiteConnection(conStr);
            sqlconnection.Open();

            SQLiteCommand sqlcommand = new SQLiteCommand(sqlStr, sqlconnection);
            sqlcommand.Parameters.AddRange(sqlParameters);

            return sqlcommand.ExecuteScalar();
        }


        //4.封装SqlDataAdapter Fill（一次读取查询到的所有数据，填充datatable）

        public static DataTable GetFill(string sqlStr, params SQLiteParameter[] sqlParameters)
        {
            DataTable dt = new DataTable();
            SQLiteConnection sqlConnection = new SQLiteConnection(conStr);
            sqlConnection.Open();
            using (SQLiteDataAdapter sqlDataAdapter = new SQLiteDataAdapter(sqlStr, sqlConnection))
            {
                sqlDataAdapter.SelectCommand.Parameters.AddRange(sqlParameters);
                sqlDataAdapter.Fill(dt);
            }

            return dt;
        }

        //5.封装SqlDataAdapter update（增删改）
        public static int GetUpdate(DataTable dt, string sqlStr, params SQLiteParameter[] sqlParameters)
        {

            SQLiteConnection sqlconnection = new SQLiteConnection(conStr);
            sqlconnection.Open();
            using (SQLiteDataAdapter sqlDataAdapter = new SQLiteDataAdapter(sqlStr, sqlconnection))
            {
                sqlDataAdapter.SelectCommand.Parameters.AddRange(sqlParameters);
                SQLiteCommandBuilder sqlCommandBuilder = new SQLiteCommandBuilder(sqlDataAdapter);

                return sqlDataAdapter.Update(dt);
            }

        }
    }
}
