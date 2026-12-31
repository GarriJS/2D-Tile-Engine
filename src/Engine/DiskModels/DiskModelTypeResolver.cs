using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Engine.DiskModels
{
	/// <summary>
	/// Represents a disk model type resolver.
	/// </summary>
	public sealed class DiskModelTypeResolver : DefaultJsonTypeInfoResolver
	{
		/// <summary>
		/// The type discriminator name.
		/// </summary>
		private const string TypeDiscriminatorName = "Type";

		/// <summary>
		/// The type map.
		/// </summary>
		private readonly Dictionary<string, Type> _typeMap = [];

		/// <summary>
		/// Registers the disk models of the assembly.
		/// </summary>
		/// <param name="assembly">The assembly.</param>
		/// <exception cref="InvalidOperationException">Thrown when a disk model has the same name as a different one already registered.</exception>
		public void RegisterAssembly(Assembly assembly)
		{
			var types = assembly.GetTypes()
								.Where(e => (false == e.IsAbstract) &&
											(true == typeof(BaseDiskModel).IsAssignableFrom(e)))
								.ToArray();

			foreach (var type in types)
				this.Register(type);
		}

		/// <summary>
		/// Registers the type.
		/// </summary>
		/// <typeparam name="T">The base disk model type.</typeparam>
		/// <exception cref="InvalidOperationException">Thrown when a different disk model with the same name is already registered.</exception>
		public void RegisterType<T>() where T : BaseDiskModel
		{
			this.Register(typeof(T));
		}

		/// <summary>
		/// Registers the type under its name. Registering the same type again does nothing.
		/// </summary>
		/// <remarks>
		/// The name is what is saved to disk, so two types sharing it cannot both be read back. Replacing one with the other would
		/// load the wrong type with no message, so it fails at start-up instead.
		/// </remarks>
		/// <param name="type">The disk model type.</param>
		/// <exception cref="InvalidOperationException">Thrown when a different disk model with the same name is already registered.</exception>
		private void Register(Type type)
		{
			if (true == this._typeMap.TryGetValue(type.Name, out var registeredType))
			{
				if (registeredType == type)
					return;

				throw new InvalidOperationException($"The disk models {registeredType.FullName} and {type.FullName} share the name '{type.Name}', which is saved as their type. Rename one of them.");
			}

			this._typeMap[type.Name] = type;
		}

		/// <summary>
		/// Gets the type info.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <param name="options">The options.</param>
		/// <returns>The JSON type info.</returns>
		public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
		{
			var info = base.GetTypeInfo(type, options);

			if ((true == typeof(BaseDiskModel).IsAssignableFrom(type)) &&
				(true == type.IsAbstract))
			{
				info.PolymorphismOptions = new JsonPolymorphismOptions
				{
					TypeDiscriminatorPropertyName = TypeDiscriminatorName,
					IgnoreUnrecognizedTypeDiscriminators = false
				};

				foreach (var (name, derivedType) in this._typeMap)
					if (true == type.IsAssignableFrom(derivedType))
						info.PolymorphismOptions.DerivedTypes.Add(
							new JsonDerivedType(derivedType, name));
			}

			return info;
		}
	}
}
