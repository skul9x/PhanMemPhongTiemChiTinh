using System;
using System.ComponentModel;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000064 RID: 100
	internal class ConnectionProtocolDescriptor : PropertyDescriptor
	{
		// Token: 0x0600052E RID: 1326 RVA: 0x0001F0CC File Offset: 0x0001E0CC
		public ConnectionProtocolDescriptor(string name, Attribute[] attr) : base(name, attr)
		{
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001F0D6 File Offset: 0x0001E0D6
		public override bool CanResetValue(object component)
		{
			return true;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001F0D9 File Offset: 0x0001E0D9
		public override Type ComponentType
		{
			get
			{
				return typeof(MySqlConnectionStringBuilder);
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001F0E8 File Offset: 0x0001E0E8
		public override object GetValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			return mySqlConnectionStringBuilder.ConnectionProtocol;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0001F107 File Offset: 0x0001E107
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001F10A File Offset: 0x0001E10A
		public override Type PropertyType
		{
			get
			{
				return typeof(MySqlConnectionProtocol);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001F118 File Offset: 0x0001E118
		public override void ResetValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			mySqlConnectionStringBuilder.ConnectionProtocol = MySqlConnectionProtocol.Sockets;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001F134 File Offset: 0x0001E134
		public override void SetValue(object component, object value)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			mySqlConnectionStringBuilder.ConnectionProtocol = (MySqlConnectionProtocol)value;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001F154 File Offset: 0x0001E154
		public override bool ShouldSerializeValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			return mySqlConnectionStringBuilder.ConnectionProtocol != MySqlConnectionProtocol.Sockets;
		}
	}
}
