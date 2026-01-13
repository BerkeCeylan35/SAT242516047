using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace OgretmenPerformansTakip.Extensions
{
    public static class Extensions_SqlParameter
    {
        public static SqlParameter AddParameter(this SqlCommand command, string name, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
            return parameter;
        }
    }
}