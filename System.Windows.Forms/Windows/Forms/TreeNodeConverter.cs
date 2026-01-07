using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	/// <summary>Provides a type converter to convert <see cref="T:System.Windows.Forms.TreeNode" /> objects to and from various other representations.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000412 RID: 1042
	public class TreeNodeConverter : TypeConverter
	{
		/// <summary>Gets a value indicating whether this converter can convert an object to the given destination type using the context.</summary>
		/// <returns>true if this converter can perform the conversion; otherwise, false.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param>
		/// <param name="destinationType">A <see cref="T:System.Type" /> that represents the type you wish to convert to. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060048E9 RID: 18665 RVA: 0x0002792C File Offset: 0x00025B2C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		/// <returns>An <see cref="T:System.Object" /> that represents the converted value.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" />. If null is passed, the current culture is assumed. </param>
		/// <param name="value">The <see cref="T:System.Object" /> to convert. </param>
		/// <param name="destinationType">The <see cref="T:System.Type" /> to convert the <paramref name="value" /> parameter to. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060048EA RID: 18666 RVA: 0x00132E4C File Offset: 0x0013104C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(InstanceDescriptor) && value is TreeNode)
			{
				TreeNode treeNode = (TreeNode)value;
				MemberInfo constructor;
				object[] arguments;
				if (treeNode.ImageIndex == -1 || treeNode.SelectedImageIndex == -1)
				{
					if (treeNode.Nodes.Count == 0)
					{
						constructor = typeof(TreeNode).GetConstructor(new Type[]
						{
							typeof(string)
						});
						arguments = new object[]
						{
							treeNode.Text
						};
					}
					else
					{
						constructor = typeof(TreeNode).GetConstructor(new Type[]
						{
							typeof(string),
							typeof(TreeNode[])
						});
						TreeNode[] array = new TreeNode[treeNode.Nodes.Count];
						treeNode.Nodes.CopyTo(array, 0);
						arguments = new object[]
						{
							treeNode.Text,
							array
						};
					}
				}
				else if (treeNode.Nodes.Count == 0)
				{
					constructor = typeof(TreeNode).GetConstructor(new Type[]
					{
						typeof(string),
						typeof(int),
						typeof(int)
					});
					arguments = new object[]
					{
						treeNode.Text,
						treeNode.ImageIndex,
						treeNode.SelectedImageIndex
					};
				}
				else
				{
					constructor = typeof(TreeNode).GetConstructor(new Type[]
					{
						typeof(string),
						typeof(int),
						typeof(int),
						typeof(TreeNode[])
					});
					TreeNode[] array2 = new TreeNode[treeNode.Nodes.Count];
					treeNode.Nodes.CopyTo(array2, 0);
					arguments = new object[]
					{
						treeNode.Text,
						treeNode.ImageIndex,
						treeNode.SelectedImageIndex,
						array2
					};
				}
				if (constructor != null)
				{
					return new InstanceDescriptor(constructor, arguments, false);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
