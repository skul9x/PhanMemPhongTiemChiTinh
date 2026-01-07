using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Windows.Forms.Design;

namespace System.Windows.Forms.PropertyGridInternal
{
	/// <summary>Represents the Properties tab on a <see cref="T:System.Windows.Forms.PropertyGrid" /> control.</summary>
	// Token: 0x02000510 RID: 1296
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class PropertiesTab : PropertyTab
	{
		/// <summary>Gets the name of the Properties tab.</summary>
		/// <returns>The string “Properties”.</returns>
		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x060054EA RID: 21738 RVA: 0x00163FF8 File Offset: 0x001621F8
		public override string TabName
		{
			get
			{
				return SR.GetString("PBRSToolTipProperties");
			}
		}

		/// <summary>Gets the Help keyword that is to be associated with this tab.</summary>
		/// <returns>The string “vs.properties”.</returns>
		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x060054EB RID: 21739 RVA: 0x00164004 File Offset: 0x00162204
		public override string HelpKeyword
		{
			get
			{
				return "vs.properties";
			}
		}

		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the default property.</returns>
		/// <param name="obj"></param>
		// Token: 0x060054EC RID: 21740 RVA: 0x0016400C File Offset: 0x0016220C
		public override PropertyDescriptor GetDefaultProperty(object obj)
		{
			PropertyDescriptor propertyDescriptor = base.GetDefaultProperty(obj);
			if (propertyDescriptor == null)
			{
				PropertyDescriptorCollection properties = this.GetProperties(obj);
				if (properties != null)
				{
					for (int i = 0; i < properties.Count; i++)
					{
						if ("Name".Equals(properties[i].Name))
						{
							propertyDescriptor = properties[i];
							break;
						}
					}
				}
			}
			return propertyDescriptor;
		}

		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that contains the properties.</returns>
		/// <param name="component">The component to retrieve properties from. </param>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that indicates the attributes of the properties to retrieve. </param>
		// Token: 0x060054ED RID: 21741 RVA: 0x00142431 File Offset: 0x00140631
		public override PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes)
		{
			return this.GetProperties(null, component, attributes);
		}

		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that contains the properties matching the specified context and attributes.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context to retrieve properties from. </param>
		/// <param name="component">The component to retrieve properties from. </param>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that indicates the attributes of the properties to retrieve. </param>
		// Token: 0x060054EE RID: 21742 RVA: 0x00164064 File Offset: 0x00162264
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object component, Attribute[] attributes)
		{
			if (attributes == null)
			{
				attributes = new Attribute[]
				{
					BrowsableAttribute.Yes
				};
			}
			if (context == null)
			{
				return TypeDescriptor.GetProperties(component, attributes);
			}
			TypeConverter typeConverter = (context.PropertyDescriptor == null) ? TypeDescriptor.GetConverter(component) : context.PropertyDescriptor.Converter;
			if (typeConverter == null || !typeConverter.GetPropertiesSupported(context))
			{
				return TypeDescriptor.GetProperties(component, attributes);
			}
			return typeConverter.GetProperties(context, component, attributes);
		}
	}
}
