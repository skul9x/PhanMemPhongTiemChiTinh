using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Security.Permissions;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides a property and a method for accessing the computer's serial ports.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200002E RID: 46
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Ports
	{
		/// <summary>
		///               Creates and opens a <see cref="T:System.IO.Ports.SerialPort" /> object.
		///           </summary>
		/// <returns>
		///               An open <see cref="T:System.IO.Ports.SerialPort" /> object, configured with the supplied arguments.
		///           </returns>
		/// <param name="portName">String. Required. Name of the port to open.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06000188 RID: 392 RVA: 0x00007EAC File Offset: 0x00006EAC
		public SerialPort OpenSerialPort(string portName)
		{
			SerialPort serialPort = new SerialPort(portName);
			serialPort.Open();
			return serialPort;
		}

		/// <summary>
		///               Creates and opens a <see cref="T:System.IO.Ports.SerialPort" /> object.
		///           </summary>
		/// <returns>
		///               An open <see cref="T:System.IO.Ports.SerialPort" /> object, configured with the supplied arguments.
		///           </returns>
		/// <param name="portName">String. Required. Name of the port to open.
		///           </param>
		/// <param name="baudRate">Integer. Baud rate of the port.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06000189 RID: 393 RVA: 0x00007EC8 File Offset: 0x00006EC8
		public SerialPort OpenSerialPort(string portName, int baudRate)
		{
			SerialPort serialPort = new SerialPort(portName, baudRate);
			serialPort.Open();
			return serialPort;
		}

		/// <summary>
		///               Creates and opens a <see cref="T:System.IO.Ports.SerialPort" /> object.
		///           </summary>
		/// <returns>
		///               An open <see cref="T:System.IO.Ports.SerialPort" /> object, configured with the supplied arguments.
		///           </returns>
		/// <param name="portName">String. Required. Name of the port to open.
		///           </param>
		/// <param name="baudRate">Integer. Baud rate of the port.
		///           </param>
		/// <param name="parity">
		///   <see cref="T:System.IO.Ports.Parity" />. Parity of the port.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600018A RID: 394 RVA: 0x00007EE4 File Offset: 0x00006EE4
		public SerialPort OpenSerialPort(string portName, int baudRate, Parity parity)
		{
			SerialPort serialPort = new SerialPort(portName, baudRate, parity);
			serialPort.Open();
			return serialPort;
		}

		/// <summary>
		///               Creates and opens a <see cref="T:System.IO.Ports.SerialPort" /> object.
		///           </summary>
		/// <returns>
		///               An open <see cref="T:System.IO.Ports.SerialPort" /> object, configured with the supplied arguments.
		///           </returns>
		/// <param name="portName">String. Required. Name of the port to open.
		///           </param>
		/// <param name="baudRate">Integer. Baud rate of the port.
		///           </param>
		/// <param name="parity">
		///   <see cref="T:System.IO.Ports.Parity" />. Parity of the port.
		///           </param>
		/// <param name="dataBits">Integer. Data-bit setting of the port.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600018B RID: 395 RVA: 0x00007F04 File Offset: 0x00006F04
		public SerialPort OpenSerialPort(string portName, int baudRate, Parity parity, int dataBits)
		{
			SerialPort serialPort = new SerialPort(portName, baudRate, parity, dataBits);
			serialPort.Open();
			return serialPort;
		}

		/// <summary>
		///               Creates and opens a <see cref="T:System.IO.Ports.SerialPort" /> object.
		///           </summary>
		/// <returns>
		///               An open <see cref="T:System.IO.Ports.SerialPort" /> object, configured with the supplied arguments.
		///           </returns>
		/// <param name="portName">String. Required. Name of the port to open.
		///           </param>
		/// <param name="baudRate">Integer. Baud rate of the port.
		///           </param>
		/// <param name="parity">
		///   <see cref="T:System.IO.Ports.Parity" />. Parity of the port.
		///           </param>
		/// <param name="dataBits">Integer. Data-bit setting of the port.
		///           </param>
		/// <param name="stopBits">
		///   <see cref="T:System.IO.Ports.StopBits" />. Stop-bit setting of the port.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x0600018C RID: 396 RVA: 0x00007F24 File Offset: 0x00006F24
		public SerialPort OpenSerialPort(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
		{
			SerialPort serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
			serialPort.Open();
			return serialPort;
		}

		/// <summary>
		///               Gets a collection of the names of the serial ports on the computer.
		///           </summary>
		/// <returns>
		///               A collection of the names of the serial ports on the computer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00007F48 File Offset: 0x00006F48
		public ReadOnlyCollection<string> SerialPortNames
		{
			get
			{
				string[] portNames = SerialPort.GetPortNames();
				List<string> list = new List<string>();
				foreach (string item in portNames)
				{
					list.Add(item);
				}
				return new ReadOnlyCollection<string>(list);
			}
		}
	}
}
