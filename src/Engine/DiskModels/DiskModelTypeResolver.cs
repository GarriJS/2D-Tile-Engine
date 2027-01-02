using Engine.DiskModels.Monogame.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Engine.DiskModels
{
	/// <summary>
	/// Represents a disk model type resolver, which saves an abstract disk model with the name of its concrete type, and
	/// offers the serializer options every disk model save and load uses.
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
		/// Initializes the resolver and the serializer options that use it.
		/// </summary>
		public DiskModelTypeResolver()
		{
			var rectangleConverter = new RectangleJsonConverter();
			this.SerializerOptions = new JsonSerializerOptions
			{
				Converters = { rectangleConverter },
				TypeInfoResolver = this,
			};
		}

		/// <summary>
		/// Gets the serializer options for saving and loading disk models: this resolver, so abstract models keep their concrete
		/// type, and the converter for MonoGame rectangles.
		/// </summary>
		/// <remarks>
		/// The options cache what they learn about each type on first use, so every assembly must be registered before the
		/// first save or load, as the engine does at start-up. To change a setting, such as indenting, copy them with
		/// <c>new JsonSerializerOptions(SerializerOptions)</c> and change the copy.
		/// </remarks>
		public JsonSerializerOptions SerializerOptions { get; }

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
