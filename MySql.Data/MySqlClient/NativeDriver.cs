using System;
using System.Collections;
using System.IO;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000062 RID: 98
	internal class NativeDriver : Driver
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x0001C81E File Offset: 0x0001B81E
		public NativeDriver(MySqlConnectionStringBuilder settings) : base(settings)
		{
			this.isOpen = false;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001C830 File Offset: 0x0001B830
		~NativeDriver()
		{
			this.Close();
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001C85C File Offset: 0x0001B85C
		public ClientFlags Flags
		{
			get
			{
				return this.connectionFlags;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0001C864 File Offset: 0x0001B864
		public override bool SupportsBatch
		{
			get
			{
				if ((this.Flags & ClientFlags.MULTI_STATEMENTS) != (ClientFlags)0)
				{
					if (this.version.isAtLeast(4, 1, 0) && !this.version.isAtLeast(4, 1, 10))
					{
						object obj = this.serverProps["query_cache_type"];
						object obj2 = this.serverProps["query_cache_size"];
						if (obj != null && obj.Equals("ON") && obj2 != null && !obj2.Equals("0"))
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001C8E8 File Offset: 0x0001B8E8
		private void ExecuteCommand(DBCmd cmd, byte[] bytes, int length)
		{
			try
			{
				this.stream.StartOutput((ulong)((long)length + 1L), true);
				this.stream.WriteByte((byte)cmd);
				if (length > 0)
				{
					this.stream.Write(bytes, 0, length);
				}
				this.stream.Flush();
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.isOpen = false;
					this.Close();
				}
				throw;
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001C95C File Offset: 0x0001B95C
		private void ReadOk(bool read)
		{
			try
			{
				if (read)
				{
					this.stream.OpenPacket();
				}
				byte b = (byte)this.stream.ReadByte();
				if (b != 0)
				{
					throw new MySqlException("Out of sync with server", true, null);
				}
				this.stream.ReadFieldLength();
				this.stream.ReadFieldLength();
				if (this.stream.HasMoreData)
				{
					this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
					this.stream.ReadInteger(2);
					if (this.stream.HasMoreData)
					{
						this.stream.ReadLenString();
					}
				}
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.isOpen = false;
					this.Close();
				}
				throw;
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001CA1C File Offset: 0x0001BA1C
		public override void SetDatabase(string dbName)
		{
			byte[] bytes = base.Encoding.GetBytes(dbName);
			this.ExecuteCommand(DBCmd.INIT_DB, bytes, bytes.Length);
			this.ReadOk(true);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001CA48 File Offset: 0x0001BA48
		public override void Configure(MySqlConnection conn)
		{
			base.Configure(conn);
			this.stream.MaxPacketSize = (ulong)this.maxPacketSize;
			this.stream.Encoding = base.Encoding;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001CA74 File Offset: 0x0001BA74
		public override void Open()
		{
			base.Open();
			try
			{
				if (base.Settings.ConnectionProtocol == MySqlConnectionProtocol.SharedMemory)
				{
					SharedMemoryStream sharedMemoryStream = new SharedMemoryStream(base.Settings.SharedMemoryName);
					sharedMemoryStream.Open(base.Settings.ConnectionTimeout);
					this.baseStream = sharedMemoryStream;
				}
				else
				{
					string pipeName = base.Settings.PipeName;
					if (base.Settings.ConnectionProtocol != MySqlConnectionProtocol.NamedPipe)
					{
						pipeName = null;
					}
					StreamCreator streamCreator = new StreamCreator(base.Settings.Server, base.Settings.Port, pipeName);
					this.baseStream = streamCreator.GetStream(base.Settings.ConnectionTimeout);
				}
				if (this.baseStream == null)
				{
					throw new Exception();
				}
			}
			catch (Exception inner)
			{
				throw new MySqlException(Resources.UnableToConnectToHost, 1042, inner);
			}
			if (this.baseStream == null)
			{
				throw new MySqlException("Unable to connect to any of the specified MySQL hosts");
			}
			int num = 16581375;
			this.stream = new MySqlStream(this.baseStream, this.encoding, false);
			this.stream.OpenPacket();
			this.protocol = this.stream.ReadByte();
			string versionString = this.stream.ReadString();
			this.version = DBVersion.Parse(versionString);
			this.threadId = this.stream.ReadInteger(4);
			this.encryptionSeed = this.stream.ReadString();
			if (this.version.isAtLeast(4, 0, 8))
			{
				num = 16777215;
			}
			this.serverCaps = (ClientFlags)0;
			if (this.stream.HasMoreData)
			{
				this.serverCaps = (ClientFlags)this.stream.ReadInteger(2);
			}
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.serverCharSetIndex = this.stream.ReadInteger(1);
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
				this.stream.SkipBytes(13);
				string str = this.stream.ReadString();
				this.encryptionSeed += str;
			}
			this.SetConnectionFlags();
			this.stream.StartOutput(0UL, false);
			this.stream.WriteInteger((long)this.connectionFlags, this.version.isAtLeast(4, 1, 0) ? 4 : 2);
			if (this.connectionString.UseSSL && (this.serverCaps & ClientFlags.SSL) != (ClientFlags)0)
			{
				this.stream.Flush();
				this.StartSSL();
				this.stream.StartOutput(0UL, false);
				this.stream.WriteInteger((long)this.connectionFlags, this.version.isAtLeast(4, 1, 0) ? 4 : 2);
			}
			this.stream.WriteInteger((long)num, this.version.isAtLeast(4, 1, 0) ? 4 : 3);
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.stream.WriteByte(8);
				this.stream.Write(new byte[23]);
			}
			this.Authenticate();
			if ((this.connectionFlags & ClientFlags.COMPRESS) != (ClientFlags)0)
			{
				this.stream = new MySqlStream(this.baseStream, this.encoding, true);
			}
			this.stream.Version = this.version;
			this.stream.MaxBlockSize = num;
			this.isOpen = true;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001CDA4 File Offset: 0x0001BDA4
		private void StartSSL()
		{
			RemoteCertificateValidationCallback userCertificateValidationCallback = new RemoteCertificateValidationCallback(NativeDriver.NoServerCheckValidation);
			SslStream sslStream = new SslStream(this.baseStream, true, userCertificateValidationCallback, null);
			try
			{
				X509CertificateCollection clientCertificates = new X509CertificateCollection();
				sslStream.AuthenticateAsClient(string.Empty, clientCertificates, SslProtocols.Default, false);
				this.baseStream = sslStream;
				this.stream = new MySqlStream(sslStream, this.encoding, false);
				this.stream.SequenceByte = 2;
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001CE20 File Offset: 0x0001BE20
		private static bool NoServerCheckValidation(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return true;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001CE24 File Offset: 0x0001BE24
		private void SetConnectionFlags()
		{
			ClientFlags clientFlags = ClientFlags.FOUND_ROWS;
			if (this.version.isAtLeast(4, 1, 1))
			{
				clientFlags |= ClientFlags.PROTOCOL_41;
				clientFlags |= ClientFlags.TRANSACTIONS;
				if (this.connectionString.AllowBatch)
				{
					clientFlags |= ClientFlags.MULTI_STATEMENTS;
				}
				clientFlags |= ClientFlags.MULTI_RESULTS;
			}
			else if (this.version.isAtLeast(4, 1, 0))
			{
				clientFlags |= ClientFlags.RESERVED;
			}
			if ((this.serverCaps & ClientFlags.LONG_FLAG) != (ClientFlags)0)
			{
				clientFlags |= ClientFlags.LONG_FLAG;
			}
			if ((this.serverCaps & ClientFlags.COMPRESS) != (ClientFlags)0 && this.connectionString.UseCompression)
			{
				clientFlags |= ClientFlags.COMPRESS;
			}
			if (this.protocol > 9)
			{
				clientFlags |= ClientFlags.LONG_PASSWORD;
			}
			else
			{
				clientFlags &= ~ClientFlags.LONG_PASSWORD;
			}
			clientFlags |= ClientFlags.LOCAL_FILES;
			if (base.Settings.InteractiveSession)
			{
				clientFlags |= ClientFlags.INTERACTIVE;
			}
			if ((this.serverCaps & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null && this.connectionString.Database.Length > 0)
			{
				clientFlags |= ClientFlags.CONNECT_WITH_DB;
			}
			if ((this.serverCaps & ClientFlags.SECURE_CONNECTION) != (ClientFlags)0)
			{
				clientFlags |= ClientFlags.SECURE_CONNECTION;
			}
			if ((this.serverCaps & ClientFlags.SSL) != (ClientFlags)0 && this.connectionString.UseSSL)
			{
				clientFlags |= ClientFlags.SSL;
			}
			this.connectionFlags = clientFlags;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001CF58 File Offset: 0x0001BF58
		private void Authenticate411()
		{
			if ((this.connectionFlags & ClientFlags.SECURE_CONNECTION) == (ClientFlags)0)
			{
				this.AuthenticateOld();
			}
			this.stream.Write(Crypt.Get411Password(this.connectionString.Password, this.encryptionSeed));
			if ((this.connectionFlags & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null)
			{
				this.stream.WriteString(this.connectionString.Database);
			}
			this.stream.Flush();
			this.stream.OpenPacket();
			if (this.stream.IsLastPacket)
			{
				this.stream.StartOutput(0UL, false);
				this.stream.WriteString(Crypt.EncryptPassword(this.connectionString.Password, this.encryptionSeed.Substring(0, 8), true));
				this.stream.Flush();
				this.ReadOk(true);
				return;
			}
			this.ReadOk(false);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001D03C File Offset: 0x0001C03C
		private void AuthenticateOld()
		{
			this.stream.WriteString(Crypt.EncryptPassword(this.connectionString.Password, this.encryptionSeed, this.protocol > 9));
			if ((this.connectionFlags & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null)
			{
				this.stream.WriteString(this.connectionString.Database);
			}
			this.stream.Flush();
			this.ReadOk(true);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001D0B3 File Offset: 0x0001C0B3
		public void Authenticate()
		{
			this.stream.WriteString(this.connectionString.UserID);
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.Authenticate411();
				return;
			}
			this.AuthenticateOld();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001D0E8 File Offset: 0x0001C0E8
		public override void Reset()
		{
			this.stream.StartOutput(0UL, true);
			this.stream.WriteByte(17);
			this.Authenticate();
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001D10B File Offset: 0x0001C10B
		public override void Query(byte[] bytes, int length)
		{
			if (base.Settings.Logging)
			{
				Logger.LogCommand(DBCmd.QUERY, this.encoding.GetString(bytes, 0, length));
			}
			this.ExecuteCommand(DBCmd.QUERY, bytes, length);
			this.serverStatus |= ServerStatusFlags.AnotherQuery;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001D148 File Offset: 0x0001C148
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					if (this.isOpen)
					{
						this.ExecuteCommand(DBCmd.QUIT, null, 0);
					}
					if (this.stream != null)
					{
						this.stream.Close();
					}
					this.stream = null;
				}
				catch (Exception)
				{
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001D1A0 File Offset: 0x0001C1A0
		public override bool Ping()
		{
			bool result;
			try
			{
				this.ExecuteCommand(DBCmd.PING, null, 0);
				this.ReadOk(true);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001D1D8 File Offset: 0x0001C1D8
		public override long ReadResult(ref ulong affectedRows, ref long lastInsertId)
		{
			if ((this.serverStatus & (ServerStatusFlags.MoreResults | ServerStatusFlags.AnotherQuery)) == (ServerStatusFlags)0)
			{
				return -1L;
			}
			lastInsertId = -1L;
			this.stream.OpenPacket();
			long num = this.stream.ReadFieldLength();
			if (num > 0L)
			{
				return num;
			}
			if (-1L == num)
			{
				string filename = this.stream.ReadString();
				this.SendFileToServer(filename);
				return this.ReadResult(ref affectedRows, ref lastInsertId);
			}
			this.serverStatus &= ~(ServerStatusFlags.MoreResults | ServerStatusFlags.AnotherQuery);
			affectedRows = (ulong)this.stream.ReadFieldLength();
			lastInsertId = this.stream.ReadFieldLength();
			if (this.version.isAtLeast(4, 1, 0))
			{
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
				this.warningCount = this.stream.ReadInteger(2);
				if (this.stream.HasMoreData)
				{
					this.stream.ReadLenString();
				}
			}
			return num;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001D2B0 File Offset: 0x0001C2B0
		private void SendFileToServer(string filename)
		{
			byte[] buffer = new byte[8196];
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Open);
				int num2;
				for (long num = fileStream.Length; num > 0L; num -= (long)num2)
				{
					num2 = fileStream.Read(buffer, 4, (int)((num > 8192L) ? 8192L : num));
					this.stream.SendEntirePacketDirectly(buffer, num2);
				}
				this.stream.SendEntirePacketDirectly(buffer, 0);
			}
			catch (Exception ex)
			{
				throw new MySqlException("Error during LOAD DATA LOCAL INFILE", ex);
			}
			finally
			{
				fileStream.Close();
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001D354 File Offset: 0x0001C354
		public override bool SkipDataRow()
		{
			bool flag = true;
			if (!this.stream.HasMoreData)
			{
				flag = this.FetchDataRow(-1, 0, 0);
			}
			if (flag)
			{
				this.stream.SkipPacket();
			}
			return flag;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001D38C File Offset: 0x0001C38C
		private void ReadNullMap(int fieldCount)
		{
			this.nullMap = null;
			byte[] array = new byte[(fieldCount + 9) / 8];
			this.stream.ReadByte();
			this.stream.Read(array, 0, array.Length);
			this.nullMap = new BitArray(array);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001D3D8 File Offset: 0x0001C3D8
		public override IMySqlValue ReadColumnValue(int index, MySqlField field, IMySqlValue valObject)
		{
			long num = -1L;
			bool isNull;
			if (this.nullMap != null)
			{
				isNull = this.nullMap[index + 2];
			}
			else
			{
				num = this.stream.ReadFieldLength();
				isNull = (num == -1L);
			}
			this.stream.Encoding = field.Encoding;
			return valObject.ReadValue(this.stream, num, isNull);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001D434 File Offset: 0x0001C434
		public override void SkipColumnValue(IMySqlValue valObject)
		{
			long num = -1L;
			if (this.nullMap == null)
			{
				num = this.stream.ReadFieldLength();
				if (num == -1L)
				{
					return;
				}
			}
			if (num > -1L)
			{
				this.stream.SkipBytes((int)num);
				return;
			}
			valObject.SkipValue(this.stream);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001D480 File Offset: 0x0001C480
		public override MySqlField[] ReadColumnMetadata(int count)
		{
			MySqlField[] array = new MySqlField[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.GetFieldMetaData();
			}
			this.ReadEOF();
			return array;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001D4B0 File Offset: 0x0001C4B0
		private MySqlField GetFieldMetaData()
		{
			this.stream.Encoding = this.encoding;
			MySqlField mySqlField;
			if (this.version.isAtLeast(4, 1, 0))
			{
				mySqlField = this.GetFieldMetaData41();
			}
			else
			{
				this.stream.OpenPacket();
				mySqlField = new MySqlField(this.connection);
				mySqlField.Encoding = this.encoding;
				mySqlField.TableName = this.stream.ReadLenString();
				mySqlField.ColumnName = this.stream.ReadLenString();
				mySqlField.ColumnLength = this.stream.ReadNBytes();
				MySqlDbType type = (MySqlDbType)this.stream.ReadNBytes();
				this.stream.ReadByte();
				ColumnFlags flags;
				if ((this.Flags & ClientFlags.LONG_FLAG) != (ClientFlags)0)
				{
					flags = (ColumnFlags)this.stream.ReadInteger(2);
				}
				else
				{
					flags = (ColumnFlags)this.stream.ReadByte();
				}
				mySqlField.SetTypeAndFlags(type, flags);
				mySqlField.Scale = (byte)this.stream.ReadByte();
				if (!this.version.isAtLeast(3, 23, 15) && this.version.isAtLeast(3, 23, 0))
				{
					MySqlField mySqlField2 = mySqlField;
					mySqlField2.Scale += 1;
				}
			}
			return mySqlField;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001D5CC File Offset: 0x0001C5CC
		private MySqlField GetFieldMetaData41()
		{
			MySqlField mySqlField = new MySqlField(this.connection);
			this.stream.OpenPacket();
			mySqlField.Encoding = this.encoding;
			mySqlField.CatalogName = this.stream.ReadLenString();
			mySqlField.DatabaseName = this.stream.ReadLenString();
			mySqlField.TableName = this.stream.ReadLenString();
			mySqlField.RealTableName = this.stream.ReadLenString();
			mySqlField.ColumnName = this.stream.ReadLenString();
			mySqlField.OriginalColumnName = this.stream.ReadLenString();
			this.stream.ReadByte();
			mySqlField.CharacterSetIndex = this.stream.ReadInteger(2);
			mySqlField.ColumnLength = this.stream.ReadInteger(4);
			MySqlDbType type = (MySqlDbType)this.stream.ReadByte();
			ColumnFlags flags;
			if ((this.Flags & ClientFlags.LONG_FLAG) != (ClientFlags)0)
			{
				flags = (ColumnFlags)this.stream.ReadInteger(2);
			}
			else
			{
				flags = (ColumnFlags)this.stream.ReadByte();
			}
			mySqlField.SetTypeAndFlags(type, flags);
			mySqlField.Scale = (byte)this.stream.ReadByte();
			if (this.stream.HasMoreData)
			{
				this.stream.ReadInteger(2);
			}
			if (this.charSets != null && mySqlField.CharacterSetIndex != -1)
			{
				CharacterSet chararcterSet = CharSetMap.GetChararcterSet(base.Version, (string)this.charSets[mySqlField.CharacterSetIndex]);
				mySqlField.MaxLength = chararcterSet.byteCount;
				mySqlField.Encoding = CharSetMap.GetEncoding(this.version, (string)this.charSets[mySqlField.CharacterSetIndex]);
			}
			return mySqlField;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001D768 File Offset: 0x0001C768
		public override void ExecuteStatement(byte[] bytes)
		{
			this.ExecuteCommand(DBCmd.EXECUTE, bytes, bytes.Length);
			this.serverStatus |= ServerStatusFlags.AnotherQuery;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001D784 File Offset: 0x0001C784
		private void CheckEOF()
		{
			if (!this.stream.IsLastPacket)
			{
				throw new MySqlException("Expected end of data packet");
			}
			this.stream.ReadByte();
			if (this.version.isAtLeast(3, 0, 0) && !this.version.isAtLeast(4, 1, 0))
			{
				this.serverStatus = (ServerStatusFlags)0;
			}
			if (this.stream.HasMoreData && this.version.isAtLeast(4, 1, 0))
			{
				this.warningCount = this.stream.ReadInteger(2);
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001D81D File Offset: 0x0001C81D
		private void ReadEOF()
		{
			this.stream.OpenPacket();
			this.CheckEOF();
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001D830 File Offset: 0x0001C830
		public override int PrepareStatement(string sql, ref MySqlField[] parameters)
		{
			byte[] bytes = this.encoding.GetBytes(sql);
			this.ExecuteCommand(DBCmd.PREPARE, bytes, bytes.Length);
			this.stream.OpenPacket();
			int num = this.stream.ReadByte();
			if (num != 0)
			{
				throw new MySqlException("Expected prepared statement marker");
			}
			int result = this.stream.ReadInteger(4);
			int num2 = this.stream.ReadInteger(2);
			int num3 = this.stream.ReadInteger(2);
			this.stream.ReadInteger(3);
			if (num3 > 0)
			{
				parameters = this.ReadColumnMetadata(num3);
				for (int i = 0; i < parameters.Length; i++)
				{
					parameters[i].Encoding = this.encoding;
				}
			}
			if (num2 > 0)
			{
				while (num2-- > 0)
				{
					this.stream.OpenPacket();
					this.stream.SkipPacket();
				}
				this.ReadEOF();
			}
			return result;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001D90D File Offset: 0x0001C90D
		public override bool FetchDataRow(int statementId, int pageSize, int columns)
		{
			this.stream.OpenPacket();
			if (this.stream.IsLastPacket)
			{
				this.CheckEOF();
				return false;
			}
			this.nullMap = null;
			if (statementId > 0)
			{
				this.ReadNullMap(columns);
			}
			return true;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001D942 File Offset: 0x0001C942
		public override void CloseStatement(int id)
		{
			this.stream.StartOutput(5UL, true);
			this.stream.WriteByte(25);
			this.stream.WriteInteger((long)id, 4);
			this.stream.Flush();
		}

		// Token: 0x0400030C RID: 780
		protected int protocol;

		// Token: 0x0400030D RID: 781
		protected string encryptionSeed;

		// Token: 0x0400030E RID: 782
		protected ClientFlags connectionFlags;

		// Token: 0x0400030F RID: 783
		protected MySqlStream stream;

		// Token: 0x04000310 RID: 784
		protected Stream baseStream;

		// Token: 0x04000311 RID: 785
		private BitArray nullMap;

		// Token: 0x04000312 RID: 786
		private int warningCount;
	}
}
