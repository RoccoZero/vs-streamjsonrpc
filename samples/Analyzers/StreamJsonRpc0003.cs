namespace StreamJsonRpc0003.Violation
{
#pragma warning disable StreamJsonRpc0003
    partial class Wrapper
    {
        #region Violation
        internal interface IMyService
        {
        }

        static IJsonRpcMessageFormatter CreateFormatter() => new NerdbankMessagePackFormatter()
        {
            TypeShapeProvider = Witness.GeneratedTypeShapeProvider,
        };

        [GenerateShapeFor<int>]
        private partial class Witness;

        void Foo(Stream s)
        {
            IMyService proxy = JsonRpc.Attach<IMyService>(new LengthHeaderMessageHandler(s, s, CreateFormatter())); // StreamJsonRpc0003 diagnostic here
            using (proxy as IDisposable)
            {
            }
        }
        #endregion
    }
#pragma warning restore StreamJsonRpc0003
}

namespace StreamJsonRpc0003.Fix
{
    partial class Wrapper
    {
        #region Fix
        [JsonRpcContract, GenerateShape(IncludeMethods = MethodShapeFlags.PublicInstance)]
        internal partial interface IMyService
        {
        }

        static IJsonRpcMessageFormatter CreateFormatter() => new NerdbankMessagePackFormatter()
        {
            TypeShapeProvider = Witness.GeneratedTypeShapeProvider,
        };

        [GenerateShapeFor<int>]
        private partial class Witness;

        void Foo(Stream s)
        {
            IMyService proxy = JsonRpc.Attach<IMyService>(new LengthHeaderMessageHandler(s, s, CreateFormatter()));
            using (proxy as IDisposable)
            {
            }
        }
        #endregion
    }
}
