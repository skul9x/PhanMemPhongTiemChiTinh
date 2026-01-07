using System;
using System.ComponentModel;
using System.IO;
using System.Media;
using System.Security;
using System.Security.Permissions;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides methods for playing sounds.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000022 RID: 34
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Audio
	{
		/// <summary>
		///               Plays a .wav sound file.
		///           </summary>
		/// <param name="location">
		///               A String containing the name of the sound file 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlThread" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600011F RID: 287 RVA: 0x00006C84 File Offset: 0x00005C84
		public void Play(string location)
		{
			this.Play(location, AudioPlayMode.Background);
		}

		/// <summary>
		///               Plays a .wav sound file.
		///           </summary>
		/// <param name="location">
		///               A String containing the name of the sound file 
		///           </param>
		/// <param name="playMode">AudioPlayMode Enumeration mode for playing the sound. By default, AudioPlayMode.Background.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlThread" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000120 RID: 288 RVA: 0x00006C90 File Offset: 0x00005C90
		public void Play(string location, AudioPlayMode playMode)
		{
			this.ValidateAudioPlayModeEnum(playMode, "playMode");
			string soundLocation = this.ValidateFilename(location);
			SoundPlayer sound = new SoundPlayer(soundLocation);
			this.Play(sound, playMode);
		}

		/// <summary>
		///               Plays a .wav sound file.
		///           </summary>
		/// <param name="data">Byte array that represents the sound file.
		///           </param>
		/// <param name="playMode">AudioPlayMode Enumeration mode for playing the sound. By default, AudioPlayMode.Background.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlThread" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000121 RID: 289 RVA: 0x00006CC0 File Offset: 0x00005CC0
		public void Play(byte[] data, AudioPlayMode playMode)
		{
			if (data == null)
			{
				throw ExceptionUtils.GetArgumentNullException("data");
			}
			this.ValidateAudioPlayModeEnum(playMode, "playMode");
			MemoryStream memoryStream = new MemoryStream(data);
			this.Play(memoryStream, playMode);
			memoryStream.Close();
		}

		/// <summary>
		///               Plays a .wav sound file.
		///           </summary>
		/// <param name="stream">
		///   <see cref="T:System.IO.Stream" /> that represents the sound file.
		///           </param>
		/// <param name="playMode">AudioPlayMode Enumeration mode for playing the sound. By default, AudioPlayMode.Background.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlThread" />
		///   <IPermission class="System.Net.WebPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000122 RID: 290 RVA: 0x00006CFC File Offset: 0x00005CFC
		public void Play(Stream stream, AudioPlayMode playMode)
		{
			this.ValidateAudioPlayModeEnum(playMode, "playMode");
			if (stream == null)
			{
				throw ExceptionUtils.GetArgumentNullException("stream");
			}
			this.Play(new SoundPlayer(stream), playMode);
		}

		/// <summary>
		///               Plays a system sound.
		///           </summary>
		/// <param name="systemSound">
		///   <see cref="T:System.Media.SystemSound" /> object representing the system sound to play.
		///           </param>
		// Token: 0x06000123 RID: 291 RVA: 0x00006D28 File Offset: 0x00005D28
		public void PlaySystemSound(SystemSound systemSound)
		{
			if (systemSound == null)
			{
				throw ExceptionUtils.GetArgumentNullException("systemSound");
			}
			systemSound.Play();
		}

		/// <summary>
		///               Stops a sound playing in the background.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000124 RID: 292 RVA: 0x00006D40 File Offset: 0x00005D40
		public void Stop()
		{
			SoundPlayer sound = new SoundPlayer();
			Audio.InternalStop(sound);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006D5C File Offset: 0x00005D5C
		private void Play(SoundPlayer sound, AudioPlayMode mode)
		{
			if (this.m_Sound != null)
			{
				Audio.InternalStop(this.m_Sound);
			}
			this.m_Sound = sound;
			switch (mode)
			{
			case AudioPlayMode.WaitToComplete:
				this.m_Sound.PlaySync();
				break;
			case AudioPlayMode.Background:
				this.m_Sound.Play();
				break;
			case AudioPlayMode.BackgroundLoop:
				this.m_Sound.PlayLooping();
				break;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00006DBC File Offset: 0x00005DBC
		private static void InternalStop(SoundPlayer sound)
		{
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			try
			{
				sound.Stop();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006DF4 File Offset: 0x00005DF4
		private string ValidateFilename(string location)
		{
			if (Operators.CompareString(location, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("location");
			}
			return location;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006E1C File Offset: 0x00005E1C
		private void ValidateAudioPlayModeEnum(AudioPlayMode value, string paramName)
		{
			if (value < AudioPlayMode.WaitToComplete || value > AudioPlayMode.BackgroundLoop)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(AudioPlayMode));
			}
		}

		// Token: 0x040000F6 RID: 246
		private SoundPlayer m_Sound;
	}
}
