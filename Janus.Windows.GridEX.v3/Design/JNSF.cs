using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000057 RID: 87
	[ToolboxItem(false)]
	internal class JNSF : UserControl
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x00060031 File Offset: 0x0005E231
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00060050 File Offset: 0x0005E250
		private void a()
		{
			this.a = new TextBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new ComboBox();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(50, 30);
			this.a.Name = global::a.a("ᓝᓡᓝᒿᓊᓕᓞᓎ");
			this.a.Size = new Size(191, 20);
			this.a.TabIndex = 6;
			this.a.AutoSize = true;
			this.a.Location = new Point(2, 5);
			this.a.Name = global::a.a("ᓕᓋᓕᒽᓢᓙᓎ");
			this.a.Size = new Size(34, 13);
			this.a.TabIndex = 5;
			this.a.Text = global::a.a("ᒽᓢᓙᓎᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(2, 33);
			this.b.Name = global::a.a("ᓕᓋᓕᒿᓊᓕᓞᓎ");
			this.b.Size = new Size(37, 13);
			this.b.TabIndex = 4;
			this.b.Text = global::a.a("ᒿᓊᓕᓞᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(50, 2);
			this.a.Name = global::a.a("ᓌᓋᓘᒽᓢᓙᓎ");
			this.a.Size = new Size(191, 21);
			this.a.TabIndex = 3;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒸᓋᓎᓌᓝᒽᓢᓙᓎᒬᓘᓗᓝᓛᓘᓕ");
			base.Size = new Size(244, 56);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000602B8 File Offset: 0x0005E4B8
		public JNSF()
		{
			this.a();
			Array values = Enum.GetValues(typeof(TypeCode));
			foreach (object obj in values)
			{
				if ((TypeCode)obj != TypeCode.Object)
				{
					this.a.Items.Add(obj);
				}
			}
			this.a.SelectedIndexChanged += this.a;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00060350 File Offset: 0x0005E550
		internal object b()
		{
			return this.a(this.a.Text);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00060363 File Offset: 0x0005E563
		internal void a(object A_1)
		{
			this.a = A_1;
			this.c();
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00060374 File Offset: 0x0005E574
		private void c()
		{
			if (this.a == null)
			{
				this.a.SelectedItem = TypeCode.Empty;
				return;
			}
			if (this.a == DBNull.Value)
			{
				this.a.SelectedItem = TypeCode.DBNull;
				return;
			}
			try
			{
				this.a.SelectedItem = Type.GetTypeCode(this.a.GetType());
				string text = PropertyValue.ConvertObjectToString(this.a);
				this.a.Text = text;
			}
			catch
			{
				this.a.SelectedItem = TypeCode.String;
				this.a.Text = global::a.a("");
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00060430 File Offset: 0x0005E630
		private void a(object A_1, EventArgs A_2)
		{
			TypeCode typeCode = (TypeCode)this.a.SelectedItem;
			if (typeCode == TypeCode.Empty || typeCode == TypeCode.DBNull)
			{
				this.a.Text = global::a.a("");
				this.a.Enabled = false;
				return;
			}
			this.a.Enabled = true;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00060484 File Offset: 0x0005E684
		private object a(string A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			TypeCode typeCode = (TypeCode)this.a.SelectedItem;
			if (typeCode == TypeCode.Empty)
			{
				return null;
			}
			if (typeCode == TypeCode.DBNull)
			{
				return DBNull.Value;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (typeCode != TypeCode.Object)
			{
				try
				{
					CultureInfo provider = invariantCulture;
					switch (typeCode)
					{
					case TypeCode.Boolean:
						if (string.Compare(A_1, bool.TrueString, true) == 0)
						{
							return true;
						}
						return false;
					case TypeCode.Byte:
						return ((IConvertible)A_1).ToByte(provider);
					case TypeCode.Int16:
						return ((IConvertible)A_1).ToInt16(provider);
					case TypeCode.Int32:
						return ((IConvertible)A_1).ToInt32(provider);
					case TypeCode.Int64:
						return ((IConvertible)A_1).ToInt64(provider);
					case TypeCode.Single:
						return ((IConvertible)A_1).ToSingle(provider);
					case TypeCode.Double:
						return ((IConvertible)A_1).ToDouble(provider);
					case TypeCode.Decimal:
						return ((IConvertible)A_1).ToDecimal(provider);
					case TypeCode.DateTime:
						return ((IConvertible)A_1).ToDateTime(provider);
					}
				}
				catch
				{
				}
				return Convert.ChangeType(A_1, typeCode, invariantCulture);
			}
			return null;
		}

		// Token: 0x040004D2 RID: 1234
		private IContainer a;

		// Token: 0x040004D3 RID: 1235
		private TextBox a;

		// Token: 0x040004D4 RID: 1236
		private Label a;

		// Token: 0x040004D5 RID: 1237
		private Label b;

		// Token: 0x040004D6 RID: 1238
		private ComboBox a;

		// Token: 0x040004D7 RID: 1239
		private object a;
	}
}
