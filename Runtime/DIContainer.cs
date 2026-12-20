using System;
using System.Collections.Generic;
using System.Reflection;
#if UNITY_EDITOR
using System.Text;
#endif
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.DI
{
    internal enum BindPolicy
    {
        ErrorIfExists,
        SkipIfExists,
        Overwrite,
        Local
    }

    /// <summary>
    /// What installers bind into. Disposing it disposes, latest first, every singleton it built and every instance it
    /// was given.
    /// </summary>
    public interface IDIContainer : IDisposable
    {
        /// <summary>
        /// Binds a contract to a class built afresh on every resolve. Throws if the contract is bound already, here or
        /// in a container this falls back to.
        /// </summary>
        void BindTransient<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// Binds a contract to one instance of a class, built when first resolved. Throws if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        INonLazyBinding BindSingleton<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// Binds a contract to an instance you made, which the container then disposes. Throws if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        void BindSingletonFromInstance<TInterface>(TInterface instance);

        /// <summary>
        /// Binds every interface a class implements to one instance of it. Throws if any is bound already, here or in a
        /// container this falls back to, or if it implements none.
        /// </summary>
        INonLazyBinding BindInterfacesToSelfSingleton<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindInterfacesToSelfSingleton{TConcrete}" />, with the class itself bound too.
        /// </summary>
        INonLazyBinding BindInterfacesAndConcreteToSelfSingleton<TConcrete>() where TConcrete : class;

        /// <summary>
        /// Binds a contract to a prefab, for <see cref="IDIResolver.InstantiatePrefab{TInterface}" />. Throws if the
        /// contract is bound already, here or in a container this falls back to.
        /// </summary>
        void BindPrefab<TInterface, TConcrete>(TConcrete prefab) where TConcrete : Component, TInterface;

        /// <summary>
        /// As <see cref="BindTransient{TInterface,TConcrete}" />, doing nothing if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        void BindTransientIfNotRegistered<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingleton{TInterface,TConcrete}" />, doing nothing if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        INonLazyBinding BindSingletonIfNotRegistered<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingletonFromInstance{TInterface}" />, doing nothing if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        void BindSingletonFromInstanceIfNotRegistered<TInterface>(TInterface instance);

        /// <summary>
        /// As <see cref="BindInterfacesToSelfSingleton{TConcrete}" />, skipping each interface bound already,
        /// here or in a container this falls back to.
        /// </summary>
        INonLazyBinding BindInterfacesToSelfSingletonIfNotRegistered<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindInterfacesAndConcreteToSelfSingleton{TConcrete}" />, skipping each contract bound
        /// already, here or in a container this falls back to.
        /// </summary>
        INonLazyBinding BindInterfacesAndConcreteToSelfSingletonIfNotRegistered<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindPrefab{TInterface,TConcrete}" />, doing nothing if the contract is bound
        /// already, here or in a container this falls back to.
        /// </summary>
        void BindPrefabIfNotRegistered<TInterface, TConcrete>(TConcrete prefab) where TConcrete : Component, TInterface;

        /// <summary>
        /// As <see cref="BindTransient{TInterface,TConcrete}" />, replacing this container's binding of the contract,
        /// undisposed. Throws if a container this falls back to binds it.
        /// </summary>
        void ForceBindTransient<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingleton{TInterface,TConcrete}" />, replacing this container's binding of the contract,
        /// undisposed. Throws if a container this falls back to binds it.
        /// </summary>
        INonLazyBinding ForceBindSingleton<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingletonFromInstance{TInterface}" />, replacing this container's binding of the contract,
        /// undisposed. Throws if a container this falls back to binds it.
        /// </summary>
        void ForceBindSingletonFromInstance<TInterface>(TInterface instance);

        /// <summary>
        /// As <see cref="BindInterfacesToSelfSingleton{TConcrete}" />, replacing this container's bindings of them,
        /// undisposed. Throws if a container this falls back to binds any.
        /// </summary>
        INonLazyBinding ForceBindInterfacesToSelfSingleton<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindInterfacesAndConcreteToSelfSingleton{TConcrete}" />, replacing this container's bindings
        /// of them, undisposed. Throws if a container this falls back to binds any.
        /// </summary>
        INonLazyBinding ForceBindInterfacesAndConcreteToSelfSingleton<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindPrefab{TInterface,TConcrete}" />, replacing this container's binding of the contract.
        /// Throws if a container this falls back to binds it.
        /// </summary>
        void ForceBindPrefab<TInterface, TConcrete>(TConcrete prefab) where TConcrete : Component, TInterface;

        /// <summary>
        /// As <see cref="BindTransient{TInterface,TConcrete}" />, overriding for this container alone a binding a
        /// container it falls back to has, which keeps its own. Throws if the contract is bound in this container.
        /// </summary>
        void BindTransientLocally<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingleton{TInterface,TConcrete}" />, overriding for this container alone a binding a
        /// container it falls back to has, which keeps its own. Throws if the contract is bound in this container.
        /// </summary>
        INonLazyBinding BindSingletonLocally<TInterface, TConcrete>() where TConcrete : TInterface;

        /// <summary>
        /// As <see cref="BindSingletonFromInstance{TInterface}" />, overriding for this container alone a binding a
        /// container it falls back to has, which keeps its own. Throws if the contract is bound in this container.
        /// </summary>
        void BindSingletonFromInstanceLocally<TInterface>(TInterface instance);

        /// <summary>
        /// As <see cref="BindInterfacesToSelfSingleton{TConcrete}" />, overriding for this container alone the
        /// bindings the containers it falls back to have. Throws if any is bound in this container.
        /// </summary>
        INonLazyBinding BindInterfacesToSelfSingletonLocally<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindInterfacesAndConcreteToSelfSingleton{TConcrete}" />, overriding for this container alone
        /// the bindings the containers it falls back to have. Throws if any is bound in this container.
        /// </summary>
        INonLazyBinding BindInterfacesAndConcreteToSelfSingletonLocally<TConcrete>() where TConcrete : class;

        /// <summary>
        /// As <see cref="BindPrefab{TInterface,TConcrete}" />, overriding for this container alone a binding a
        /// container it falls back to has, which keeps its own. Throws if the contract is bound in this container.
        /// </summary>
        void BindPrefabLocally<TInterface, TConcrete>(TConcrete prefab) where TConcrete : Component, TInterface;

        /// <summary>
        /// Removes a contract's binding, returning whether it had one. Anything the container built stays its to
        /// dispose.
        /// </summary>
        bool Unbind<TInterface>();

        /// <summary>
        /// Removes a contract's binding and hands the instance back, so the container no longer disposes it.
        /// </summary>
        bool Unbind<TInterface>(TInterface instance);

        /// <summary>
        /// Removes the bindings either interfaces-to-self bind made for a class, returning whether there were any.
        /// </summary>
        bool UnbindInterfacesToSelf<TConcrete>() where TConcrete : class;

        /// <summary>
        /// Sets the container asked for whatever this one cannot resolve, before anything is bound. Throws if the chain
        /// would lead back here, or binds a contract this container binds.
        /// </summary>
        void SetFallback(IDIContainer fallback);

        /// <summary>
        /// Builds the singletons marked <see cref="INonLazyBinding.AsNonLazy" />, in the order they were marked. Call it
        /// once every installer has run and the fallback is set. Building again builds nothing twice.
        /// </summary>
        void BuildNonLazy();

        /// <summary>The container asked for whatever this one cannot resolve, or null.</summary>
        internal IDIContainer Fallback { get; }

        /// <summary>Each bound contract's factory, given the container the resolution started from.</summary>
        internal IReadOnlyDictionary<Type, Func<IDIContainer, object>> Bindings { get; }

        /// <summary>Each prefab-bound contract's factory, given the parent and the resolution under way.</summary>
        internal IReadOnlyDictionary<Type, Func<Transform, ResolutionContext, object>> PrefabBindings { get; }
    }

    /// <summary>What code resolves from: this container's bindings, then its fallbacks'. Main thread only.</summary>
    public interface IDIResolver
    {
        /// <summary>
        /// The contract's instance, built with its dependencies. In the editor, throws <c>DIBindingNotFoundException</c>
        /// when it is bound nowhere, and lists the chain when dependencies loop; a player returns null.
        /// </summary>
        T Resolve<T>();

        /// <summary>As <see cref="Resolve{T}" />, for a contract known only at run time.</summary>
        object Resolve(Type type);

        /// <summary>
        /// Instantiates the prefab bound to the contract under <paramref name="parent" />, injecting the bound component.
        /// </summary>
        TInterface InstantiatePrefab<TInterface>(Transform parent = null);

        /// <summary>Fills an existing object's <c>[Inject]</c> members, such as a component Unity built.</summary>
        void InjectInto(object instance);

        /// <summary>
        /// Instantiates a prefab nothing is bound to under <paramref name="parent" />, injecting the copy of the component
        /// passed; the prefab's other components are not injected.
        /// </summary>
        T InstantiatePrefabAndInject<T>(T prefab, Transform parent = null) where T : Component;

        /// <summary>
        /// Fills an object's <c>[Inject]</c> members, resolving from <paramref name="context" /> and its fallbacks.
        /// </summary>
        internal void InjectInto(object instance, IDIContainer context);
    }

    /// <summary>
    /// A singleton binding just made, which can be built by <see cref="IDIContainer.BuildNonLazy" /> rather than when first
    /// resolved.
    /// </summary>
    public interface INonLazyBinding
    {
        /// <summary>Has <see cref="IDIContainer.BuildNonLazy" /> build the singleton.</summary>
        void AsNonLazy();
    }

    [NoAutoStaticsCleanup]
    public sealed class DIContainer : IDIContainer, IDIResolver
    {
        private readonly Dictionary<Type, Func<IDIContainer, object>>                 m_Bindings;
        private readonly Dictionary<Type, Func<Transform, ResolutionContext, object>> m_PrefabBindings;
        private readonly Dictionary<Type, ConstructorInfo>                            m_ConstructorCache;
        private readonly Dictionary<Type, Type[]>                                     m_ConstructorParamsCache;
        private readonly Dictionary<Type, InjectInfo>                                 m_InjectCache;
        private readonly List<IDisposable>                                            m_Disposables;
        private readonly List<SingletonLazy>                                          m_NonLazy;

        private IDIContainer m_Fallback;
#if UNITY_EDITOR
        private bool         m_Disposed;
#endif

        // Made only when a bound type has an [InjectOptional] constructor parameter, which few do.
        private Dictionary<Type, bool[]> m_ConstructorOptionalCache;

#if UNITY_EDITOR
        private static readonly Stack<Type> m_ConstructionStack = new Stack<Type>(8);
#endif
        private static readonly MethodInfo  m_CreateTypedSetter = typeof(DIContainer).GetMethod(nameof(CreateTypedSetter), BindingFlags.NonPublic | BindingFlags.Static);

        public DIContainer()
        {
            m_Bindings               = new Dictionary<Type, Func<IDIContainer, object>>();
            m_PrefabBindings         = new Dictionary<Type, Func<Transform, ResolutionContext, object>>();
            m_ConstructorCache       = new Dictionary<Type, ConstructorInfo>();
            m_ConstructorParamsCache = new Dictionary<Type, Type[]>();
            m_InjectCache            = new Dictionary<Type, InjectInfo>();
            m_Disposables            = new List<IDisposable>();
            m_NonLazy                = new List<SingletonLazy>();
#if UNITY_EDITOR
            m_Disposed               = false;
#endif

            // Found first in the container a resolve starts from: a singleton gets the container it is bound in, as it is
            // built from there, and a transient the container that asked.
            m_Bindings[typeof(IDIResolver)] = context => context;
        }

        IDIContainer IDIContainer.Fallback => m_Fallback;

        void IDIContainer.SetFallback(IDIContainer fallback)
        {
#if UNITY_EDITOR
            for (IDIContainer current = fallback; current != null; current = current.Fallback)
            {
                if (ReferenceEquals(current, this))
                {
                    throw new InvalidOperationException($"{nameof(DIContainer)}::{nameof(IDIContainer.SetFallback)} The requested fallback leads back to this container, which would make resolution loop forever");
                }
            }

            // A contract bound here and in the new fallback would be overridden without a local bind saying so.
            foreach (Type type in m_Bindings.Keys)
            {
                ThrowIfBoundInFallbacks(fallback, type);
            }

            foreach (Type type in m_PrefabBindings.Keys)
            {
                ThrowIfBoundInFallbacks(fallback, type);
            }
#endif

            m_Fallback = fallback;
        }

#if UNITY_EDITOR
        private static void ThrowIfBoundInFallbacks(IDIContainer fallback, Type type)
        {
            if (IsBoundInFallbacks(fallback, type))
            {
                throw new InvalidOperationException($"{nameof(DIContainer)}::{nameof(IDIContainer.SetFallback)} [{type}] is bound in this container and in the requested fallback. Set the fallback before binding, then bind it locally to override the fallback's");
            }
        }
#endif

        void IDIContainer.BuildNonLazy()
        {
            // Emptied first, so what these resolve as they build is not taken for a resolve made too early.
            SingletonLazy[] pending = m_NonLazy.ToArray();

            m_NonLazy.Clear();

            for (int i = 0; i < pending.Length; i++)
            {
                pending[i].GetValue();
            }
        }

        IReadOnlyDictionary<Type, Func<IDIContainer, object>> IDIContainer.Bindings => m_Bindings;

        IReadOnlyDictionary<Type, Func<Transform, ResolutionContext, object>> IDIContainer.PrefabBindings => m_PrefabBindings;

        void IDIContainer.BindTransient<TInterface, TConcrete>()
        {
            BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.ErrorIfExists, false);
        }

        INonLazyBinding IDIContainer.BindSingleton<TInterface, TConcrete>()
        {
            return BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.ErrorIfExists, true);
        }

        void IDIContainer.BindSingletonFromInstance<TInterface>(TInterface instance)
        {
            BindInstance(typeof(TInterface), instance, BindPolicy.ErrorIfExists);
        }

        void IDIContainer.BindTransientIfNotRegistered<TInterface, TConcrete>()
        {
            BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.SkipIfExists, false);
        }

        INonLazyBinding IDIContainer.BindSingletonIfNotRegistered<TInterface, TConcrete>()
        {
            return BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.SkipIfExists, true);
        }

        void IDIContainer.BindSingletonFromInstanceIfNotRegistered<TInterface>(TInterface instance)
        {
            BindInstance(typeof(TInterface), instance, BindPolicy.SkipIfExists);
        }

        void IDIContainer.ForceBindTransient<TInterface, TConcrete>()
        {
            BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.Overwrite, false);
        }

        INonLazyBinding IDIContainer.ForceBindSingleton<TInterface, TConcrete>()
        {
            return BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.Overwrite, true);
        }

        void IDIContainer.ForceBindSingletonFromInstance<TInterface>(TInterface instance)
        {
            BindInstance(typeof(TInterface), instance, BindPolicy.Overwrite);
        }

        void IDIContainer.BindTransientLocally<TInterface, TConcrete>()
        {
            BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.Local, false);
        }

        INonLazyBinding IDIContainer.BindSingletonLocally<TInterface, TConcrete>()
        {
            return BindType(typeof(TInterface), typeof(TConcrete), BindPolicy.Local, true);
        }

        void IDIContainer.BindSingletonFromInstanceLocally<TInterface>(TInterface instance)
        {
            BindInstance(typeof(TInterface), instance, BindPolicy.Local);
        }

        INonLazyBinding IDIContainer.BindInterfacesToSelfSingleton<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.ErrorIfExists, false);
        }

        INonLazyBinding IDIContainer.BindInterfacesAndConcreteToSelfSingleton<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.ErrorIfExists, true);
        }

        INonLazyBinding IDIContainer.BindInterfacesToSelfSingletonIfNotRegistered<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.SkipIfExists, false);
        }

        INonLazyBinding IDIContainer.BindInterfacesAndConcreteToSelfSingletonIfNotRegistered<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.SkipIfExists, true);
        }

        INonLazyBinding IDIContainer.ForceBindInterfacesToSelfSingleton<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.Overwrite, false);
        }

        INonLazyBinding IDIContainer.ForceBindInterfacesAndConcreteToSelfSingleton<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.Overwrite, true);
        }

        INonLazyBinding IDIContainer.BindInterfacesToSelfSingletonLocally<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.Local, false);
        }

        INonLazyBinding IDIContainer.BindInterfacesAndConcreteToSelfSingletonLocally<TConcrete>()
        {
            return BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy.Local, true);
        }

        void IDIContainer.BindPrefab<TInterface, TConcrete>(TConcrete prefab)
        {
            BindPrefabInternal<TInterface, TConcrete>(prefab, BindPolicy.ErrorIfExists);
        }

        void IDIContainer.BindPrefabIfNotRegistered<TInterface, TConcrete>(TConcrete prefab)
        {
            BindPrefabInternal<TInterface, TConcrete>(prefab, BindPolicy.SkipIfExists);
        }

        void IDIContainer.ForceBindPrefab<TInterface, TConcrete>(TConcrete prefab)
        {
            BindPrefabInternal<TInterface, TConcrete>(prefab, BindPolicy.Overwrite);
        }

        void IDIContainer.BindPrefabLocally<TInterface, TConcrete>(TConcrete prefab)
        {
            BindPrefabInternal<TInterface, TConcrete>(prefab, BindPolicy.Local);
        }

        bool IDIContainer.Unbind<TInterface>()
        {
            bool unbound = UnbindContract(typeof(TInterface));

            return unbound;
        }

        bool IDIContainer.Unbind<TInterface>(TInterface instance)
        {
            bool unbound = UnbindContract(typeof(TInterface));

            IDisposable disposable = instance as IDisposable;

            // Ownership of the instance goes back to the caller, so it comes off the disposal list.
            if (disposable != null)
            {
                int index = IndexOfDisposable(disposable);

                if (index >= 0)
                {
                    m_Disposables.RemoveAt(index);
                }
            }

            return unbound;
        }

        bool IDIContainer.UnbindInterfacesToSelf<TConcrete>()
        {
            // Uses the same contract list the matching bind builds, so the two cannot drift apart. The
            // concrete type is always included: unbinding something that was never bound is a no-op, so one
            // method reverses both BindInterfacesToSelfSingleton and BindInterfacesAndConcreteToSelfSingleton.
            // Anything the container built stays on the disposal list — the container created it, so the
            // container still owns disposing it.
            Type[] contracts = GetSelfBindableContracts(typeof(TConcrete), true);

            bool unbound = false;

            for (int i = 0; i < contracts.Length; i++)
            {
                Type contract = contracts[i];

                unbound |= UnbindContract(contract);
            }

            return unbound;
        }

        private bool UnbindContract(Type type)
        {
            bool unbound = m_Bindings.Remove(type) | m_PrefabBindings.Remove(type);

            return unbound;
        }

        TInterface IDIResolver.InstantiatePrefab<TInterface>(Transform parent)
        {
            ResolutionContext context = new ResolutionContext(this, this);

            return (TInterface)InstantiatePrefabInternal(typeof(TInterface), context, parent);
        }

        T IDIResolver.InstantiatePrefabAndInject<T>(T prefab, Transform parent)
        {
#if UNITY_EDITOR
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }
#endif

            T instance = Object.Instantiate(prefab, parent);

            InjectIntoInternal(instance, this);

            return instance;
        }

        T IDIResolver.Resolve<T>()
        {
            return (T)ResolveInternal(typeof(T), this);
        }

        object IDIResolver.Resolve(Type type)
        {
            return ResolveInternal(type, this);
        }

        void IDIResolver.InjectInto(object instance)
        {
            InjectIntoInternal(instance, this);
        }

        void IDIResolver.InjectInto(object instance, IDIContainer context)
        {
            InjectIntoInternal(instance, context);
        }

        void IDisposable.Dispose()
        {
            for (int i = m_Disposables.Count - 1; i >= 0; i--)
            {
                try
                {
                    m_Disposables[i].Dispose();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            m_Disposables.Clear();
            m_NonLazy.Clear();
            m_Bindings.Clear();
            m_ConstructorCache.Clear();
            m_ConstructorParamsCache.Clear();
            m_ConstructorOptionalCache = null;
            m_PrefabBindings.Clear();
            m_InjectCache.Clear();
            m_Fallback = null;
#if UNITY_EDITOR
            m_Disposed = true;
#endif
        }

#if UNITY_EDITOR
        private static Exception BuildCircularDependencyException(Type repeating)
        {
            return new InvalidOperationException($"{nameof(DIContainer)}::{nameof(BuildCircularDependencyException)} Circular dependency detected:\n{DescribeConstructionChain(repeating)}");
        }

        /// <returns>What is being built, outermost first, then <paramref name="last" />.</returns>
        private static string DescribeConstructionChain(Type last)
        {
            Type[]        building = m_ConstructionStack.ToArray();
            StringBuilder chain    = new StringBuilder();

            // A stack's array comes newest first.
            for (int i = building.Length - 1; i >= 0; i--)
            {
                chain.Append(building[i].Name).Append(" -> ");
            }

            return chain.Append(last.Name).ToString();
        }

        private static string DescribeWhatNeeded(Type missing, MemberInfo member)
        {
            if (m_ConstructionStack.Count > 0)
            {
                return $", needed by {m_ConstructionStack.Peek().Name} (chain: {DescribeConstructionChain(missing)})";
            }

            return member == null ? string.Empty : $", needed by [Inject] {member.MemberType.ToString().ToLowerInvariant()} {member.Name} on {member.DeclaringType.Name}";
        }

        private void ThrowIfDisposed(Type type)
        {
            if (m_Disposed)
            {
                throw new ObjectDisposedException(nameof(DIContainer), $"[{type}] was asked of a container that has been disposed, as a scene's is when the scene goes");
            }
        }
#endif

        private object ResolveInternal(Type type, IDIContainer context, MemberInfo neededBy = null)
        {
#if UNITY_EDITOR
            if (m_NonLazy.Count > 0)
            {
                Debug.LogWarning($"{nameof(DIContainer)}::{nameof(ResolveInternal)} Resolving [{type}] from a container with non-lazy singletons still to build. Call {nameof(IDIContainer.BuildNonLazy)} once its installers have run and its fallback is set");
            }
#endif

            IDIContainer current = context;

            while (current != null)
            {
                if (current.Bindings.TryGetValue(type, out Func<IDIContainer, object> creator))
                {
                    return creator(context);
                }

                current = current.Fallback;
            }

#if UNITY_EDITOR
            ThrowIfDisposed(type);

            throw new DIBindingNotFoundException(type, $"{nameof(DIContainer)}::{nameof(ResolveInternal)} No binding exists for type [{type}] in container or its fallbacks{DescribeWhatNeeded(type, neededBy)}");
#else
            return null;
#endif
        }

        private object InstantiatePrefabInternal(Type type, ResolutionContext context, Transform parent)
        {
            IDIContainer current = context.Container;

            while (current != null)
            {
                if (current.PrefabBindings.TryGetValue(type, out Func<Transform, ResolutionContext, object> prefabFactory))
                {
                    return prefabFactory(parent, context);
                }

                current = current.Fallback;
            }

#if UNITY_EDITOR
            ThrowIfDisposed(type);

            throw new DIBindingNotFoundException(type, $"{nameof(DIContainer)}::{nameof(InstantiatePrefabInternal)} No binding exists for type [{type}] in container or its fallbacks");
#else
            return null;
#endif
        }

        private bool HandleExistingBinding(Type type, BindPolicy bindPolicy, string context)
        {
            if (!CanBind(type, bindPolicy, context))
            {
                return false;
            }

            if (bindPolicy == BindPolicy.Overwrite)
            {
                m_Bindings.Remove(type);
                m_PrefabBindings.Remove(type);
            }

            return true;
        }

        // Whether a contract is to be bound, throwing in the editor where the policy refuses it; changes nothing. Bound
        // already means here or in a fallback, as resolving would find it there: only a local bind overrides a fallback's.
        // A player binds over what is there, as a refusal shows on the scene's first run in the editor.
        private bool CanBind(Type type, BindPolicy bindPolicy, string context)
        {
            if (bindPolicy == BindPolicy.SkipIfExists)
            {
                return !IsBoundHere(type) && !IsBoundInFallbacks(m_Fallback, type);
            }

#if UNITY_EDITOR
            bool here   = IsBoundHere(type);
            bool behind = IsBoundInFallbacks(m_Fallback, type);

            switch (bindPolicy)
            {
                case BindPolicy.ErrorIfExists:
                    if (here)
                    {
                        throw new ArgumentException($"{nameof(DIContainer)}::{context} [{type}] has already been bound");
                    }

                    if (behind)
                    {
                        throw new ArgumentException($"{nameof(DIContainer)}::{context} [{type}] is bound in a container this falls back to. Bind it locally to override it here");
                    }

                    break;
                case BindPolicy.Overwrite:
                    if (behind)
                    {
                        throw new ArgumentException($"{nameof(DIContainer)}::{context} [{type}] is bound in a container this falls back to, which a forced bind does not replace. Bind it locally to override it here");
                    }

                    break;
                default:
                    if (here)
                    {
                        throw new ArgumentException($"{nameof(DIContainer)}::{context} [{type}] has already been bound in this container");
                    }

                    break;
            }
#endif

            return true;
        }

        private bool IsBoundHere(Type type)
        {
            return m_Bindings.ContainsKey(type) || m_PrefabBindings.ContainsKey(type);
        }

        private static bool IsBoundInFallbacks(IDIContainer fallback, Type type)
        {
            // Every container binds itself as its resolver, which no fallback's stands behind.
            if (type == typeof(IDIResolver))
            {
                return false;
            }

            for (IDIContainer current = fallback; current != null; current = current.Fallback)
            {
                if (current.Bindings.ContainsKey(type) || current.PrefabBindings.ContainsKey(type))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The lazy behind every singleton binding: builds the instance on first resolve and registers it for
        /// disposal, since the container created it.
        /// </summary>
        /// <remarks>
        /// One lazy can back several contracts, as it does for an interfaces-to-self bind. The factory still
        /// runs once, so the instance is registered for disposal once.
        /// </remarks>
        private SingletonLazy NewSingletonLazy(Type tConcrete)
        {
            return new SingletonLazy(() =>
                                     {
                                         // From this container, whichever the resolve started from: a global singleton built
                                         // from a scene's bindings would keep that scene's objects after they are disposed.
                                         object      instance   = CreateInstance(tConcrete, this);
                                         IDisposable disposable = instance as IDisposable;

                                         if (disposable != null)
                                         {
                                             m_Disposables.Add(disposable);
                                         }

                                         return instance;
                                     });
        }

        private INonLazyBinding BindType(Type tInterface, Type tConcrete, BindPolicy bindPolicy, bool singleton)
        {
            if (!HandleExistingBinding(tInterface, bindPolicy, nameof(BindType)))
            {
                return NonLazyBinding.None;
            }

            CacheConstructorAndParams(tConcrete);

            if (!singleton)
            {
                m_Bindings[tInterface] = context => CreateInstance(tConcrete, context);
                return NonLazyBinding.None;
            }

            SingletonLazy lazy = NewSingletonLazy(tConcrete);

            m_Bindings[tInterface] = _ => lazy.GetValue();

            return new NonLazyBinding(lazy, m_NonLazy);
        }

        private void BindInstance(Type tInterface, object instance, BindPolicy bindPolicy)
        {
            if (!HandleExistingBinding(tInterface, bindPolicy, nameof(BindInstance)))
            {
                return;
            }

            IDisposable disposable = instance as IDisposable;

            if (disposable != null && IndexOfDisposable(disposable) < 0)
            {
                m_Disposables.Add(disposable);
            }

            m_Bindings[tInterface] = context => instance;
        }

        /// <summary>
        /// Where an instance sits in the disposal list, or -1 if it is not tracked.
        /// </summary>
        /// <remarks>
        /// Reference-based, deliberately not <c>List.IndexOf</c> or <c>List.Contains</c>: those use
        /// <see cref="System.Collections.Generic.EqualityComparer{T}.Default"/>, so a type overriding
        /// <c>Equals</c> could match a different-but-equal object — leaving one instance undisposed when
        /// binding, or releasing the wrong one when unbinding.
        /// </remarks>
        private int IndexOfDisposable(IDisposable disposable)
        {
            for (int i = 0; i < m_Disposables.Count; i++)
            {
                if (ReferenceEquals(m_Disposables[i], disposable))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// The contracts an interfaces-to-self bind covers: every interface the type implements that is not a
        /// framework one, optionally plus the concrete type itself.
        /// </summary>
        private static Type[] GetSelfBindableContracts(Type tConcrete, bool includeConcrete)
        {
            Type[] interfaces = tConcrete.GetInterfaces();
            int    count      = includeConcrete ? 1 : 0;

            for (int i = 0; i < interfaces.Length; i++)
            {
                if (IsBindableContract(interfaces[i]))
                {
                    count++;
                }
            }

            Type[] contracts = new Type[count];
            int    next      = 0;

            for (int i = 0; i < interfaces.Length; i++)
            {
                if (IsBindableContract(interfaces[i]))
                {
                    contracts[next++] = interfaces[i];
                }
            }

            if (includeConcrete)
            {
                contracts[next] = tConcrete;
            }

            return contracts;
        }

        private static bool IsBindableContract(Type contract)
        {
            string nameSpace   = contract.Namespace;
            bool   isFramework = nameSpace == "System" || nameSpace != null && nameSpace.StartsWith("System.", StringComparison.Ordinal);
            bool   isBindable  = !isFramework;

            return isBindable;
        }

        private INonLazyBinding BindInterfacesToSelfSingletonInternal<TConcrete>(BindPolicy bindPolicy, bool includeConcrete)
        {
            Type tConcrete = typeof(TConcrete);

            Type[] typesToBind = GetSelfBindableContracts(tConcrete, includeConcrete);

#if UNITY_EDITOR
            if (typesToBind.Length == 0)
            {
                throw new InvalidOperationException($"{nameof(DIContainer)}::{nameof(BindInterfacesToSelfSingletonInternal)} Type [{tConcrete}] implements no bindable interfaces, so this call would bind nothing. Use {nameof(IDIContainer.BindInterfacesAndConcreteToSelfSingleton)} to bind the concrete type itself");
            }
#endif

            // Every contract checked before any is bound, so a refusal leaves none bound.
            if (bindPolicy != BindPolicy.SkipIfExists)
            {
                for (int i = 0; i < typesToBind.Length; i++)
                {
                    CanBind(typesToBind[i], bindPolicy, nameof(BindInterfacesToSelfSingletonInternal));
                }
            }

            CacheConstructorAndParams(tConcrete);

            SingletonLazy lazy = NewSingletonLazy(tConcrete);

            bool bound = false;

            for (int i = 0; i < typesToBind.Length; i++)
            {
                Type typeToBind = typesToBind[i];

                if (!HandleExistingBinding(typeToBind, bindPolicy, nameof(BindInterfacesToSelfSingletonInternal)))
                {
                    continue;
                }

                m_Bindings[typeToBind] = _ => lazy.GetValue();

                bound = true;
            }

            return bound ? new NonLazyBinding(lazy, m_NonLazy) : NonLazyBinding.None;
        }

        private void BindPrefabInternal<TInterface, TConcrete>(TConcrete prefab, BindPolicy bindPolicy) where TConcrete : Component, TInterface
        {
#if UNITY_EDITOR
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }
#endif

            Type interfaceType = typeof(TInterface);
            Type concreteType  = typeof(TConcrete);

            if (!HandleExistingBinding(interfaceType, bindPolicy, nameof(BindPrefabInternal)))
            {
                return;
            }

            CacheConstructorAndParams(concreteType);

            m_PrefabBindings[interfaceType] = (parent, context) =>
                                              {
                                                  TConcrete instance = Object.Instantiate(prefab, parent);

                                                  context.Resolver.InjectInto(instance, context.Container);

                                                  return instance;
                                              };
        }

        private object CreateInstance(Type concreteType, IDIContainer context)
        {
#if UNITY_EDITOR
            if (m_ConstructionStack.Contains(concreteType))
            {
                throw BuildCircularDependencyException(concreteType);
            }

            m_ConstructionStack.Push(concreteType);

            try
            {
#endif
                ConstructorInfo constructor = m_ConstructorCache[concreteType];
                Type[]          parameters  = m_ConstructorParamsCache[concreteType];

                bool[] optional = null;

                m_ConstructorOptionalCache?.TryGetValue(concreteType, out optional);

                object[] args     = ResolveArguments(constructor, parameters, optional, context);
                object   instance = constructor.Invoke(args);

                InjectIntoInternal(instance, context);

                return instance;
#if UNITY_EDITOR
            }
            finally
            {
                m_ConstructionStack.Pop();
            }
#endif
        }

        private static ConstructorInfo FindBestConstructor(Type concreteType)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            ConstructorInfo[] constructors   = concreteType.GetConstructors(flags);
            ConstructorInfo   best           = null;
            int               bestParamCount = -1;
#if UNITY_EDITOR
            bool              ambiguous      = false;
#endif

            for (int i = 0; i < constructors.Length; i++)
            {
                ConstructorInfo constructor = constructors[i];

                if (constructor.IsDefined(typeof(ObsoleteAttribute), inherit: true))
                {
                    continue;
                }

                int count = constructor.GetParameters().Length;

                if (count > bestParamCount)
                {
                    best           = constructor;
                    bestParamCount = count;
#if UNITY_EDITOR
                    ambiguous      = false;
#endif
                }
#if UNITY_EDITOR
                else if (count == bestParamCount)
                {
                    ambiguous = true;
                }
#endif
            }

#if UNITY_EDITOR
            if (best == null)
            {
                throw new InvalidOperationException($"{nameof(DIContainer)}::{nameof(FindBestConstructor)} Type [{concreteType}] has no usable constructors.");
            }

            if (ambiguous)
            {
                ConstructorInfo[] usable = Array.FindAll(constructors, c => !c.IsDefined(typeof(ObsoleteAttribute), inherit: true));

                throw BuildAmbiguousConstructorException(concreteType, usable, bestParamCount);
            }
#endif

            return best;
        }

#if UNITY_EDITOR
        private static Exception BuildAmbiguousConstructorException(Type concreteType, ConstructorInfo[] constructors, int paramCount)
        {
            StringBuilder builder = new StringBuilder();

            builder.Append(nameof(DIContainer)).Append("::").Append(nameof(FindBestConstructor));
            builder.Append(" Type [").Append(concreteType).Append("] has more than one constructor taking ").Append(paramCount);
            builder.Append(" parameters, so which one to inject is undecidable. Give the type one widest constructor, or mark the ones the container must not use with [Obsolete]. Candidates:");

            for (int i = 0; i < constructors.Length; i++)
            {
                Type[] parameterTypes = GetParameterTypes(constructors[i]);

                if (parameterTypes.Length != paramCount)
                {
                    continue;
                }

                builder.Append("\n    ").Append(concreteType.Name).Append('(');

                for (int p = 0; p < parameterTypes.Length; p++)
                {
                    if (p > 0)
                    {
                        builder.Append(", ");
                    }

                    builder.Append(parameterTypes[p].Name);
                }

                builder.Append(')');
            }

            InvalidOperationException exception = new InvalidOperationException(builder.ToString());

            return exception;
        }
#endif

        /// <summary>
        /// The arguments for a constructor or an injected method. An <c>[InjectOptional]</c> parameter whose own contract
        /// is bound nowhere takes the default it declares, or null; a contract that is bound but fails further down still
        /// throws, as any real fault must.
        /// </summary>
        private object[] ResolveArguments(MethodBase method, Type[] parameters, bool[] optional, IDIContainer context)
        {
            if (parameters.Length == 0)
            {
                return Array.Empty<object>();
            }

            object[] args = new object[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                if (optional != null && optional[i] && !IsBound(parameters[i], context))
                {
                    args[i] = DefaultArgument(method.GetParameters()[i]);

                    continue;
                }

                args[i] = ResolveInternal(parameters[i], context, method);
            }

            return args;
        }

        private bool IsBoundOnChain(Type type)
        {
            for (IDIContainer current = this; current != null; current = current.Fallback)
            {
                if (current.Bindings.ContainsKey(type) || current.PrefabBindings.ContainsKey(type))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsBound(Type type, IDIContainer context)
        {
            for (IDIContainer current = context; current != null; current = current.Fallback)
            {
                if (current.Bindings.ContainsKey(type))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether every contract an optional member needs is bound, not counting a parameter that is itself optional.
        /// </summary>
        private static bool AreDependenciesBound(InjectMember entry, IDIContainer context)
        {
            for (int i = 0; i < entry.Dependencies.Length; i++)
            {
                bool optionalParameter = entry.OptionalDependencies != null && entry.OptionalDependencies[i];

                if (!optionalParameter && !IsBound(entry.Dependencies[i], context))
                {
                    return false;
                }
            }

            return true;
        }

        private static object DefaultArgument(ParameterInfo parameter)
        {
            if (parameter.HasDefaultValue)
            {
                return parameter.DefaultValue;
            }

            object value = parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null;

            return value;
        }

        /// <returns>Which parameters are <c>[InjectOptional]</c>, or null when none is, as for most.</returns>
        private static bool[] GetOptionalParameters(MethodBase method)
        {
            ParameterInfo[] parameters = method.GetParameters();
            bool[]          optional   = null;

            for (int i = 0; i < parameters.Length; i++)
            {
                if (!parameters[i].IsDefined(typeof(InjectOptionalAttribute), true))
                {
                    continue;
                }

                optional ??= new bool[parameters.Length];

                optional[i] = true;
            }

            return optional;
        }

        private static Type[] GetParameterTypes(MethodBase method)
        {
            ParameterInfo[] parameters     = method.GetParameters();
            Type[]          parameterTypes = new Type[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                parameterTypes[i] = parameters[i].ParameterType;
            }

            return parameterTypes;
        }

        private void CacheConstructorAndParams(Type concreteType)
        {
            if (!m_ConstructorCache.TryGetValue(concreteType, out ConstructorInfo constructorInfo))
            {
                constructorInfo                  = FindBestConstructor(concreteType);
                m_ConstructorCache[concreteType] = constructorInfo;
            }

            if (!m_ConstructorParamsCache.TryGetValue(concreteType, out Type[] parameterTypes))
            {
                parameterTypes                         = GetParameterTypes(constructorInfo);
                m_ConstructorParamsCache[concreteType] = parameterTypes;

                bool[] optional = GetOptionalParameters(constructorInfo);

                if (optional != null)
                {
                    m_ConstructorOptionalCache ??= new Dictionary<Type, bool[]>();

                    m_ConstructorOptionalCache[concreteType] = optional;
                }
            }

            EnsureInjectInfo(concreteType);
        }

        private InjectInfo EnsureInjectInfo(Type type)
        {
            if (m_InjectCache.TryGetValue(type, out InjectInfo injectInfo))
            {
                return injectInfo;
            }

            injectInfo          = BuildInjectInfo(type);
            m_InjectCache[type] = injectInfo;

            return injectInfo;
        }

        private static Action<object, object> CreateSetter(PropertyInfo property)
        {
            MethodInfo setter = property.GetSetMethod(true);

            if (setter == null || setter.IsStatic)
            {
                return null;
            }

            Type targetType = property.DeclaringType;
            Type valueType  = property.PropertyType;

            if (targetType == null || targetType.IsValueType || valueType.IsValueType)
            {
                return null;
            }

            MethodInfo factory = m_CreateTypedSetter.MakeGenericMethod(targetType, valueType);

            Action<object, object> boxed = (Action<object, object>)factory.Invoke(null, new object[] { setter });

            return boxed;
        }

        private static Action<object, object> CreateTypedSetter<TTarget, TValue>(MethodInfo setter)
            where TTarget : class
            where TValue : class
        {
            Action<TTarget, TValue> typed = (Action<TTarget, TValue>)Delegate.CreateDelegate(typeof(Action<TTarget, TValue>), setter);

            return (target, value) => typed((TTarget)target, (TValue)value);
        }

        private static bool IsInjectable(MemberInfo member, out bool optional)
        {
            if (member.IsDefined(typeof(InjectAttribute), true))
            {
                optional = false;

                return true;
            }

            optional = member.IsDefined(typeof(InjectOptionalAttribute), true);

            return optional;
        }

        private static InjectInfo BuildInjectInfo(Type concreteType)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            List<InjectMember>  members = new List<InjectMember>();
            HashSet<MethodInfo> seen    = new HashSet<MethodInfo>();

            // Walked a level at a time with DeclaredOnly, because GetFields/GetProperties/GetMethods return
            // inherited public and protected members but never private members of base types — so [Inject] on
            // a private base-class field was silently skipped despite InjectAttribute declaring
            // Inherited = true. It stops at Unity's own classes, which declare nothing injectable and are most of a
            // component's members.
            for (Type type = concreteType; type != null && type != typeof(object) && type != typeof(MonoBehaviour) && type != typeof(ScriptableObject); type = type.BaseType)
            {
                const BindingFlags declared = flags | BindingFlags.DeclaredOnly;

                FieldInfo[] fields = type.GetFields(declared);

                for (int i = 0; i < fields.Length; i++)
                {
                    FieldInfo field = fields[i];

                    // Fields cannot be overridden, so every one found is distinct storage and needs no
                    // de-duplication.
                    if (IsInjectable(field, out bool fieldOptional))
                    {
                        members.Add(new InjectMember(field, fieldOptional, new[] { field.FieldType }, null, null));
                    }
                }

                PropertyInfo[] properties = type.GetProperties(declared);

                for (int i = 0; i < properties.Length; i++)
                {
                    PropertyInfo property = properties[i];

#if UNITY_EDITOR
                    if (!property.CanWrite && IsInjectable(property, out _))
                    {
                        throw new InvalidOperationException($"{nameof(DIContainer)}::{nameof(BuildInjectInfo)} Property [{type.Name}.{property.Name}] is marked for injection but has no setter, so nothing can fill it. Give it one; a private one will do");
                    }
#endif

                    if (!property.CanWrite || !IsInjectable(property, out bool propertyOptional))
                    {
                        continue;
                    }

                    if (!seen.Add(property.GetSetMethod(true).GetBaseDefinition()))
                    {
                        continue;
                    }

                    members.Add(new InjectMember(property, propertyOptional, new[] { property.PropertyType }, CreateSetter(property), null));
                }

                MethodInfo[] methods = type.GetMethods(declared);

                for (int i = 0; i < methods.Length; i++)
                {
                    MethodInfo method = methods[i];

                    if (method.IsStatic || !IsInjectable(method, out bool methodOptional))
                    {
                        continue;
                    }

                    // An override and the method it overrides appear at two levels; GetBaseDefinition maps both
                    // to the same declaration so it is injected once, by the most derived version.
                    if (!seen.Add(method.GetBaseDefinition()))
                    {
                        continue;
                    }

                    members.Add(new InjectMember(method, methodOptional, GetParameterTypes(method), null, GetOptionalParameters(method)));
                }
            }

            return members.Count == 0 ? InjectInfo.Empty : new InjectInfo(members.ToArray());
        }

        private void InjectIntoInternal(object instance, IDIContainer context)
        {
#if UNITY_EDITOR
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }
#endif

            Object unityObj = instance as Object;

            // A destroyed Unity object keeps its reference; only Unity's equality calls it null.
            if (!ReferenceEquals(unityObj, null) && unityObj == null)
            {
                return;
            }

            InjectInfo injectInfo = EnsureInjectInfo(instance.GetType());

            if (ReferenceEquals(injectInfo, InjectInfo.Empty))
            {
                return;
            }

            for (int i = 0; i < injectInfo.Members.Length; i++)
            {
                InjectMember entry = injectInfo.Members[i];

                // Decided before anything resolves, so a contract that is bound but fails further down still throws.
                if (entry.Optional && !AreDependenciesBound(entry, context))
                {
                    continue;
                }

                FieldInfo    field    = entry.Member as FieldInfo;
                PropertyInfo property = entry.Member as PropertyInfo;
                MethodInfo   method   = entry.Member as MethodInfo;

                if (field != null)
                {
                    // No delegate path: a field has no setter method to bind one to.
                    field.SetValue(instance, ResolveInternal(entry.Dependencies[0], context, field));
                }
                else if (property != null)
                {
                    object value = ResolveInternal(entry.Dependencies[0], context, property);

                    if (entry.Setter != null)
                    {
                        entry.Setter(instance, value);
                    }
                    else
                    {
                        property.SetValue(instance, value);
                    }
                }
                else if (method != null)
                {
                    object[] args = ResolveArguments(method, entry.Dependencies, entry.OptionalDependencies, context);

                    method.Invoke(instance, args);
                }
            }
        }
    }

    [NoAutoStaticsCleanup]
    internal sealed class NonLazyBinding : INonLazyBinding
    {
        internal static readonly INonLazyBinding None = new NonLazyBinding(null, null);

        private readonly SingletonLazy       m_Lazy;
        private readonly List<SingletonLazy> m_Pending;

        internal NonLazyBinding(SingletonLazy lazy, List<SingletonLazy> pending)
        {
            m_Lazy    = lazy;
            m_Pending = pending;
        }

        void INonLazyBinding.AsNonLazy()
        {
            m_Pending?.Add(m_Lazy);
        }
    }

    internal sealed class SingletonLazy
    {
        private object m_Value;
        private bool   m_Created;

        private readonly Func<object> m_Factory;

        internal SingletonLazy(Func<object> factory)
        {
            m_Factory = factory;
        }

        internal object GetValue()
        {
            if (!m_Created)
            {
                m_Value   = m_Factory();
                m_Created = true;
            }

            return m_Value;
        }
    }
}
