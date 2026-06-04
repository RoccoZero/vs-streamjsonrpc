namespace Proxies
{
    partial class ClientSample
    {
        static async Task WithoutProxies(Stream rpcStream)
        {
            #region WithoutProxies
            using JsonRpc jsonRpc = new(new LengthHeaderMessageHandler(rpcStream, rpcStream, CreateFormatter()));
            int sum = await jsonRpc.InvokeAsync<int>("AddAsync", 2, 5);
            #endregion
        }

        #region WithProxies
        static async Task WithProxies(Stream rpcStream)
        {
            ICalculator calc = JsonRpc.Attach<ICalculator>(new LengthHeaderMessageHandler(rpcStream, rpcStream, CreateFormatter()));
            using (calc as IDisposable)
            {
                int sum = await calc.AddAsync(2, 5);
            }
        }

        static IJsonRpcMessageFormatter CreateFormatter() => new NerdbankMessagePackFormatter()
        {
            TypeShapeProvider = Witness.GeneratedTypeShapeProvider,
        };

        [GenerateShapeFor<int>]
        private partial class Witness;

        [JsonRpcContract, GenerateShape(IncludeMethods = MethodShapeFlags.PublicInstance)]
        internal partial interface ICalculator
        {
            Task<int> AddAsync(int a, int b);
        }
        #endregion

        partial class ServerWithoutInterface
        {
            #region ServerWithoutInterface
            class Calculator
            {
                public int Add(int a, int b) => a + b;
            }
            #endregion
        }

        partial class ServerWithInterface
        {
            #region ServerWithInterface
            class Calculator : ICalculator
            {
                public Task<int> AddAsync(int a, int b) => Task.FromResult(a + b);
            }
            #endregion
        }
    }
}
