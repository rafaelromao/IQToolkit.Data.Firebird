// Copyright (c) Microsoft Corporation.  All rights reserved.
// This source code is made available under the terms of the Microsoft Public License (MS-PL)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using FirebirdSql.Data.FirebirdClient;

namespace IQToolkit.Data.FirebirdClient {
    using IQToolkit.Data.Common;

    public class FirebirdQueryProvider : DbEntityProvider {
        public FirebirdQueryProvider(FbConnection connection, QueryMapping mapping)
            : base(connection, mapping, QueryPolicy.Default) {
        }

        public FirebirdQueryProvider(FbConnection connection, QueryMapping mapping, QueryPolicy policy)
            : base(connection, mapping, policy) {
        }

        public override DbEntityProvider New(DbConnection connection, QueryMapping mapping, QueryPolicy policy) {
            return new FirebirdQueryProvider((FbConnection)connection, mapping, policy);
        }

        public static string GetConnectionString(string databaseName) {
            return string.Format(@"initial catalog={0};data source=LocalHost;user id=SYSDBA;password=masterkey", databaseName);
        }

        protected override bool BufferResultRows {
            get { return true; }
        }

        protected override void AddParameter(DbCommand command, QueryParameter parameter, object value) {
            TSqlType sqlType = (TSqlType)parameter.QueryType;
            if (sqlType == null)
                sqlType = (TSqlType)this.Language.TypeSystem.GetColumnType(parameter.Type);
            var p = ((FbCommand)command).Parameters.Add(parameter.Name, ToFbType(sqlType.SqlDbType), sqlType.Length);
            if (sqlType.Precision != 0)
                p.Precision = (byte)sqlType.Precision;
            if (sqlType.Scale != 0)
                p.Scale = (byte)sqlType.Scale;
            p.Value = value ?? DBNull.Value;
        }

        protected FbDbType ToFbType(SqlDbType dbType) {
            switch (dbType) {
                case SqlDbType.BigInt:
                    return FbDbType.BigInt;
                case SqlDbType.Binary:
                    return FbDbType.Binary;
                case SqlDbType.NChar:
                case SqlDbType.Char:
                    return FbDbType.Text;
                case SqlDbType.Date:
                    return FbDbType.Date;
                case SqlDbType.DateTime:
                case SqlDbType.SmallDateTime:
                    return FbDbType.TimeStamp;
                case SqlDbType.Decimal:
                    return FbDbType.Decimal;
                case SqlDbType.Float:
                    return FbDbType.Float;
                case SqlDbType.Image:
                    return FbDbType.Binary;
                case SqlDbType.Int:
                    return FbDbType.Integer;
                case SqlDbType.Money:
                case SqlDbType.SmallMoney:
                    return FbDbType.Decimal;
                case SqlDbType.NVarChar:
                case SqlDbType.VarChar:
                    return FbDbType.VarChar;
                case SqlDbType.SmallInt:
                    return FbDbType.SmallInt;
                case SqlDbType.NText:
                case SqlDbType.Text:
                    return FbDbType.Text;
                case SqlDbType.Time:
                    return FbDbType.Time;
                case SqlDbType.Timestamp:
                    return FbDbType.TimeStamp;
                case SqlDbType.UniqueIdentifier:
                    return FbDbType.Guid;
                case SqlDbType.VarBinary:
                    return FbDbType.Binary;
                case SqlDbType.Xml:
                    return FbDbType.Text;
                default:
                    throw new NotSupportedException(string.Format("The SQL type '{0}' is not supported", dbType));
            }
        }
    }
}
