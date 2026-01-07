using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	/// <summary>Contains values of properties that a component might need only occasionally.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000314 RID: 788
	[Serializable]
	public class OwnerDrawPropertyBag : MarshalByRefObject, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" /> class. </summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> value.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> value.</param>
		// Token: 0x06003222 RID: 12834 RVA: 0x000E188C File Offset: 0x000DFA8C
		protected OwnerDrawPropertyBag(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "Font")
				{
					this.font = (Font)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "ForeColor")
				{
					this.foreColor = (Color)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "BackColor")
				{
					this.backColor = (Color)serializationEntry.Value;
				}
			}
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x000E1943 File Offset: 0x000DFB43
		internal OwnerDrawPropertyBag()
		{
		}

		/// <summary>Gets or sets the font of the text displayed by the component.</summary>
		/// <returns>The <see cref="T:System.Drawing.Font" /> to apply to the text displayed by the component. The default is null.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000E1961 File Offset: 0x000DFB61
		// (set) Token: 0x06003225 RID: 12837 RVA: 0x000E1969 File Offset: 0x000DFB69
		public Font Font
		{
			get
			{
				return this.font;
			}
			set
			{
				this.font = value;
			}
		}

		/// <summary>Gets or sets the foreground color of the component.</summary>
		/// <returns>The foreground color of the component. The default is <see cref="F:System.Drawing.Color.Empty" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x000E1972 File Offset: 0x000DFB72
		// (set) Token: 0x06003227 RID: 12839 RVA: 0x000E197A File Offset: 0x000DFB7A
		public Color ForeColor
		{
			get
			{
				return this.foreColor;
			}
			set
			{
				this.foreColor = value;
			}
		}

		/// <summary>Gets or sets the background color for the component.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the background color of the component. The default is <see cref="F:System.Drawing.Color.Empty" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x000E1983 File Offset: 0x000DFB83
		// (set) Token: 0x06003229 RID: 12841 RVA: 0x000E198B File Offset: 0x000DFB8B
		public Color BackColor
		{
			get
			{
				return this.backColor;
			}
			set
			{
				this.backColor = value;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600322A RID: 12842 RVA: 0x000E1994 File Offset: 0x000DFB94
		internal IntPtr FontHandle
		{
			get
			{
				if (this.fontWrapper == null)
				{
					this.fontWrapper = new Control.FontHandleWrapper(this.Font);
				}
				return this.fontWrapper.Handle;
			}
		}

		/// <summary>Returns whether the <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" /> contains all default values.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" /> contains all default values; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600322B RID: 12843 RVA: 0x000E19BA File Offset: 0x000DFBBA
		public virtual bool IsEmpty()
		{
			return this.Font == null && this.foreColor.IsEmpty && this.backColor.IsEmpty;
		}

		/// <summary>Copies an <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" />.</summary>
		/// <returns>A new <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" />.</returns>
		/// <param name="value">The <see cref="T:System.Windows.Forms.OwnerDrawPropertyBag" /> to be copied.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600322C RID: 12844 RVA: 0x000E19E0 File Offset: 0x000DFBE0
		public static OwnerDrawPropertyBag Copy(OwnerDrawPropertyBag value)
		{
			object obj = OwnerDrawPropertyBag.internalSyncObject;
			OwnerDrawPropertyBag result;
			lock (obj)
			{
				OwnerDrawPropertyBag ownerDrawPropertyBag = new OwnerDrawPropertyBag();
				if (value == null)
				{
					result = ownerDrawPropertyBag;
				}
				else
				{
					ownerDrawPropertyBag.backColor = value.backColor;
					ownerDrawPropertyBag.foreColor = value.foreColor;
					ownerDrawPropertyBag.Font = value.font;
					result = ownerDrawPropertyBag;
				}
			}
			return result;
		}

		/// <summary>Populates the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="si">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x0600322D RID: 12845 RVA: 0x000E1A50 File Offset: 0x000DFC50
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			si.AddValue("BackColor", this.BackColor);
			si.AddValue("ForeColor", this.ForeColor);
			si.AddValue("Font", this.Font);
		}

		// Token: 0x04001E5E RID: 7774
		private Font font;

		// Token: 0x04001E5F RID: 7775
		private Color foreColor = Color.Empty;

		// Token: 0x04001E60 RID: 7776
		private Color backColor = Color.Empty;

		// Token: 0x04001E61 RID: 7777
		private Control.FontHandleWrapper fontWrapper;

		// Token: 0x04001E62 RID: 7778
		private static object internalSyncObject = new object();
	}
}
