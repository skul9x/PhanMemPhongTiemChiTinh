using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The ComClassAttribute attribute instructs the compiler to add metadata that allows a class to be exposed as a COM object.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005B RID: 91
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class ComClassAttribute : Attribute
	{
		/// <summary>
		///               Initializes a new instance of the ComClassAttribute class.
		///           </summary>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000F928 File Offset: 0x0000E928
		public ComClassAttribute()
		{
			this.m_InterfaceShadows = false;
		}

		/// <summary>
		///               Initializes a new instance of the ComClassAttribute class.
		///           </summary>
		/// <param name="_ClassID">
		///               Initializes the value of the ClassID property that is used to uniquely identify a class.
		///           </param>
		// Token: 0x060002F7 RID: 759 RVA: 0x0000F938 File Offset: 0x0000E938
		public ComClassAttribute(string _ClassID)
		{
			this.m_InterfaceShadows = false;
			this.m_ClassID = _ClassID;
		}

		/// <summary>
		///               Initializes a new instance of the ComClassAttribute class.
		///           </summary>
		/// <param name="_ClassID">
		///               Initializes the value of the ClassID property that is used to uniquely identify a class.
		///           </param>
		/// <param name="_InterfaceID">
		///               Initializes the value of the InterfaceID property that is used to uniquely identify an interface.
		///           </param>
		// Token: 0x060002F8 RID: 760 RVA: 0x0000F950 File Offset: 0x0000E950
		public ComClassAttribute(string _ClassID, string _InterfaceID)
		{
			this.m_InterfaceShadows = false;
			this.m_ClassID = _ClassID;
			this.m_InterfaceID = _InterfaceID;
		}

		/// <summary>
		///               Initializes a new instance of the ComClassAttribute class.
		///           </summary>
		/// <param name="_ClassID">
		///               Initializes the value of the ClassID property that is used to uniquely identify a class.
		///           </param>
		/// <param name="_InterfaceID">
		///               Initializes the value of the InterfaceID property that is used to uniquely identify an interface.
		///           </param>
		/// <param name="_EventId">
		///               Initializes the value of the EventID property that is used to uniquely identify an event.
		///           </param>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000F970 File Offset: 0x0000E970
		public ComClassAttribute(string _ClassID, string _InterfaceID, string _EventId)
		{
			this.m_InterfaceShadows = false;
			this.m_ClassID = _ClassID;
			this.m_InterfaceID = _InterfaceID;
			this.m_EventID = _EventId;
		}

		/// <summary>
		///               Gets a class ID used to uniquely identify a class.
		///           </summary>
		/// <returns>
		///               Read-only. A string that can be used by the compiler to uniquely identify the class when a COM object is created.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000F994 File Offset: 0x0000E994
		public string ClassID
		{
			get
			{
				return this.m_ClassID;
			}
		}

		/// <summary>
		///               Gets an interface ID used to uniquely identify an interface.
		///           </summary>
		/// <returns>
		///               Read-only. A string that can be used by the compiler to uniquely identify an interface for the class when a COM object is created.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000F9A8 File Offset: 0x0000E9A8
		public string InterfaceID
		{
			get
			{
				return this.m_InterfaceID;
			}
		}

		/// <summary>
		///               Gets an event ID used to uniquely identify an event.
		///           </summary>
		/// <returns>
		///               Read only. A string that can be used by the compiler to uniquely identify an event for the class when a COM object is created.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000F9BC File Offset: 0x0000E9BC
		public string EventID
		{
			get
			{
				return this.m_EventID;
			}
		}

		/// <summary>
		///               Indicates that the COM interface name shadows another member of the class or base class.
		///           </summary>
		/// <returns>
		///               A Boolean value that indicates that the COM interface name shadows another member of the class or base class.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000F9D0 File Offset: 0x0000E9D0
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F9E4 File Offset: 0x0000E9E4
		public bool InterfaceShadows
		{
			get
			{
				return this.m_InterfaceShadows;
			}
			set
			{
				this.m_InterfaceShadows = value;
			}
		}

		// Token: 0x04000229 RID: 553
		private string m_ClassID;

		// Token: 0x0400022A RID: 554
		private string m_InterfaceID;

		// Token: 0x0400022B RID: 555
		private string m_EventID;

		// Token: 0x0400022C RID: 556
		private bool m_InterfaceShadows;
	}
}
