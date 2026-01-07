using System;

namespace System.Data.SqlClient
{
	/// <summary>Represents the set of arguments passed to the notification event handler.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001E6 RID: 486
	public class SqlNotificationEventArgs : EventArgs
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.SqlClient.SqlNotificationEventArgs" /> object. </summary>
		/// <param name="type">
		///   <see cref="T:System.Data.SqlClient.SqlNotificationType" /> value that indicates whether this notification is generated because of an actual change, or by the subscription. </param>
		/// <param name="info">
		///   <see cref="T:System.Data.SqlClient.SqlNotificationInfo" /> value that indicates the reason for the notification event. This may occur because the data in the store actually changed, or the notification became invalid (for example, it timed out). </param>
		/// <param name="source">
		///   <see cref="T:System.Data.SqlClient.SqlNotificationSource" /> value that indicates the source that generated the notification. </param>
		// Token: 0x06001E51 RID: 7761 RVA: 0x000D4A24 File Offset: 0x000D3E24
		public SqlNotificationEventArgs(SqlNotificationType type, SqlNotificationInfo info, SqlNotificationSource source)
		{
			this._info = info;
			this._source = source;
			this._type = type;
		}

		/// <summary>Gets a value that indicates whether this notification is generated because of an actual change, or by the subscription.</summary>
		/// <returns>A <see cref="T:System.Data.SqlClient.SqlNotificationType" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000D4A4C File Offset: 0x000D3E4C
		public SqlNotificationType Type
		{
			get
			{
				return this._type;
			}
		}

		/// <summary>Gets a value that indicates the reason for the notification event.</summary>
		/// <returns>A <see cref="T:System.Data.SqlClient.SqlNotificationInfo" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x000D4A60 File Offset: 0x000D3E60
		public SqlNotificationInfo Info
		{
			get
			{
				return this._info;
			}
		}

		/// <summary>Gets a value that indicates the source that generated the notification.</summary>
		/// <returns>A <see cref="T:System.Data.SqlClient.SqlNotificationSource" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000D4A74 File Offset: 0x000D3E74
		public SqlNotificationSource Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x0400114A RID: 4426
		private SqlNotificationType _type;

		// Token: 0x0400114B RID: 4427
		private SqlNotificationInfo _info;

		// Token: 0x0400114C RID: 4428
		private SqlNotificationSource _source;

		// Token: 0x0400114D RID: 4429
		internal static SqlNotificationEventArgs NotifyError = new SqlNotificationEventArgs(SqlNotificationType.Subscribe, SqlNotificationInfo.Error, SqlNotificationSource.Object);
	}
}
