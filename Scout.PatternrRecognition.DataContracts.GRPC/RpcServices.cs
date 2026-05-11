using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternrRecognition.DataContracts.GRPC
{
    public class RpcServices
    {
        const int Port = 50051;

        public   RpcServices()
        {
            Run();
        }

        public void Run() {

            Server server = null;

            try
            {
                //var serverCert = File.ReadAllText("ssl/server.crt");
                //var serverKey = File.ReadAllText("ssl/server.key");
                //var keypair = new KeyCertificatePair(serverCert, serverKey);
                //var cacert = File.ReadAllText("ssl/ca.crt");

                //var credentials = new SslServerCredentials(new List<KeyCertificatePair>() { keypair }, cacert, true);

                //var reflectionServiceImpl = new ReflectionServiceImpl(GreetingService.Descriptor, ServerReflection.Descriptor);

                //server = new Server()
                //{
                //    Services = {
                //        GreetingService.BindService(new GreetingServiceImpl()),
                //        ServerReflection.BindService(reflectionServiceImpl)
                //    },
                //    Ports = { new ServerPort("localhost", Port, ServerCredentials.Insecure) }// credentials) }
                //};

                server.Start();
                Console.WriteLine("The server is listening on the port : " + Port);
                Console.ReadKey();
            }
            catch (IOException e)
            {
                Console.WriteLine("The server failed to start : " + e.Message);
                throw;
            }
            finally
            {
                if (server != null)
                    server.ShutdownAsync().Wait();
            }
        }

    }
}
