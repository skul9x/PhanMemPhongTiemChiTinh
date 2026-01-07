using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Data.Common
{
	/// <summary>Associates a security action with a custom security attribute. </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002EE RID: 750
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public abstract class DBDataPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DBDataPermissionAttribute" />.</summary>
		/// <param name="action">One of the security action values representing an action that can be performed by declarative security.</param>
		// Token: 0x06002FB3 RID: 12211 RVA: 0x0012D79C File Offset: 0x0012CB9C
		protected DBDataPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		/// <summary>Gets or sets a value indicating whether a blank password is allowed.</summary>
		/// <returns>true if a blank password is allowed; otherwise false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x0012D7B0 File Offset: 0x0012CBB0
		// (set) Token: 0x06002FB5 RID: 12213 RVA: 0x0012D7C4 File Offset: 0x0012CBC4
		public bool AllowBlankPassword
		{
			get
			{
				return this._allowBlankPassword;
			}
			set
			{
				this._allowBlankPassword = value;
			}
		}

		/// <summary>Gets or sets a permitted connection string.</summary>
		/// <returns>A permitted connection string.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002FB6 RID: 12214 RVA: 0x0012D7D8 File Offset: 0x0012CBD8
		// (set) Token: 0x06002FB7 RID: 12215 RVA: 0x0012D7F8 File Offset: 0x0012CBF8
		public string ConnectionString
		{
			get
			{
				string connectionString = this._connectionString;
				if (connectionString == null)
				{
					return string.Empty;
				}
				return connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		/// <summary>Identifies whether the list of connection string parameters identified by the <see cref="P:System.Data.Common.DBDataPermissionAttribute.KeyRestrictions" /> property are the only connection string parameters allowed.</summary>
		/// <returns>One of the <see cref="T:System.Data.KeyRestrictionBehavior" /> values.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x0012D80C File Offset: 0x0012CC0C
		// (set) Token: 0x06002FB9 RID: 12217 RVA: 0x0012D820 File Offset: 0x0012CC20
		public KeyRestrictionBehavior KeyRestrictionBehavior
		{
			get
			{
				return this._behavior;
			}
			set
			{
				if (value <= KeyRestrictionBehavior.PreventUsage)
				{
					this._behavior = value;
					return;
				}
				throw ADP.InvalidKeyRestrictionBehavior(value);
			}
		}

		/// <summary>Gets or sets connection string parameters that are allowed or disallowed.</summary>
		/// <returns>One or more connection string parameters that are allowed or disallowed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002FBA RID: 12218 RVA: 0x0012D840 File Offset: 0x0012CC40
		// (set) Token: 0x06002FBB RID: 12219 RVA: 0x0012D860 File Offset: 0x0012CC60
		public string KeyRestrictions
		{
			get
			{
				string restrictions = this._restrictions;
				if (restrictions == null)
				{
					return ADP.StrEmpty;
				}
				return restrictions;
			}
			set
			{
				this._restrictions = value;
			}
		}

		/// <summary>Identifies whether the attribute should serialize the connection string.</summary>
		/// <returns>true if the attribute should serialize the connection string; otherwise false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06002FBC RID: 12220 RVA: 0x0012D874 File Offset: 0x0012CC74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeConnectionString()
		{
			return this._connectionString != null;
		}

		/// <summary>Identifies whether the attribute should serialize the set of key restrictions.</summary>
		/// <returns>true if the attribute should serialize the set of key restrictions; otherwise false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06002FBD RID: 12221 RVA: 0x0012D88C File Offset: 0x0012CC8C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyRestrictions()
		{
			return this._restrictions != null;
		}

		// Token: 0x04001D21 RID: 7457
		private bool _allowBlankPassword;

		// Token: 0x04001D22 RID: 7458
		private string _connectionString;

		// Token: 0x04001D23 RID: 7459
		private string _restrictions;

		// Token: 0x04001D24 RID: 7460
		private KeyRestrictionBehavior _behavior;
	}
}
