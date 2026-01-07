using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000186 RID: 390
	public class ImageEditor : UITypeEditor
	{
		// Token: 0x06001F04 RID: 7940 RVA: 0x000C357C File Offset: 0x000C177C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = a.a("ᒪᓕᓕᒉᓒᓖᓊᓐᓎᒉᒯᓒᓕᓎᓜᒑᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒤᒓᓎᓖᓏᒤᒓᓠᓖᓏᒒᓥᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒤᒓᓎᓖᓏᒤᒓᓠᓖᓏᓥᒫᓒᓝᓖᓊᓙᒉᓏᓒᓕᓎᓜᒉᒑᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒒᓥᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᓥᒶᓎᓝᓊᓏᓒᓕᓎᓜᒑᒓᓎᓖᓏᒤᒓᓠᓖᓏᒒᓥᒓᓎᓖᓏᒤᒓᓠᓖᓏ");
				DialogResult dialogResult = openFileDialog.ShowDialog();
				if (dialogResult == DialogResult.OK)
				{
					FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
					if (fileInfo.Exists)
					{
						value = Image.FromFile(openFileDialog.FileName);
					}
				}
			}
			return value;
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000C35DA File Offset: 0x000C17DA
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000C35F0 File Offset: 0x000C17F0
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance != null;
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000C3600 File Offset: 0x000C1800
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				Image image = e.Value as Image;
				if (image != null)
				{
					try
					{
						e.Graphics.DrawImage(image, e.Bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
						return;
					}
					catch
					{
					}
				}
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
			}
		}
	}
}
