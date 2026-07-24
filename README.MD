#Comandos .NET

```bash
#Adicionar o pacote RabbitMQ ao Producer:

dotnet add .\Producer\Producer.csproj package RabbitMQ.Client

#Adicionar o pacote RabbitMQ ao Consumer:

dotnet add .\Consumer\Consumer.csproj package RabbitMQ.Client

#Restaurar os pacotes:

dotnet restore

#Compilar toda a solução:

dotnet build

#Compilar somente o Producer:

dotnet build .\Producer\Producer.csproj

#Compilar somente o Consumer:

dotnet build .\Consumer\Consumer.csproj

#Executar diretamente sem Docker:

dotnet run --project .\Producer\Producer.csproj
dotnet run --project .\Consumer\Consumer.csproj
```

#Docker Compose

```bash
#Validar o arquivo Compose:

docker compose config

#Construir todas as imagens:

docker compose build

#Construir sem utilizar cache:

docker compose build --no-cache

#Construir somente o Producer:

docker compose build --no-cache producer

#Construir somente o Consumer:

docker compose build --no-cache consumer

#Subir todos os containers:

docker compose up -d --build

#Subir somente RabbitMQ e Consumer:

docker compose up -d --build rabbitmq consumer

#Subir sem segundo plano, exibindo os logs:

docker compose up --build

#Parar e remover os containers do Compose:

docker compose down

Esse comando preserva o volume do RabbitMQ.

#Não utilize este comando se quiser preservar os dados:

docker compose down -v

#Executar o Producer

#Como o Producer utiliza Console.ReadLine(), execute interativamente:

docker compose run --rm producer

#Esse comando:

cria um container temporário;
executa o Producer;
permite digitar a mensagem;
remove o container ao terminar.

#Cada execução envia uma nova mensagem:

docker compose run --rm producer
Executar o Consumer

#Executar interativamente:

docker compose run --rm consumer

#Encerrar com:

Ctrl + C

#Executar continuamente em segundo plano:

docker compose up -d consumer

#Acompanhar as mensagens recebidas:

docker compose logs -f consumer
```

#Logs

```bash
#Ver logs de todos os serviços:

docker compose logs -f

#Logs somente do RabbitMQ:

docker compose logs -f rabbitmq

#Logs somente do Producer:

docker compose logs -f producer

#Logs somente do Consumer:

docker compose logs -f consumer

#Logs usando o nome direto do container:

docker logs -f rabbitmq
docker logs -f consumer-rabbitmq
```

#Consultar os containers

```bash
#Containers em execução:

docker ps

#Todos os containers, incluindo os encerrados:

docker ps -a

#Containers do Compose:

docker compose ps
docker compose ps -a

#Inspecionar um container:

docker inspect rabbitmq
Acessar o terminal dos containers

#Terminal do RabbitMQ:

docker exec -it rabbitmq bash

#Caso bash não exista:

docker exec -it rabbitmq sh

#Terminal do Consumer:

docker exec -it consumer-rabbitmq sh

#Sair do container:

exit
Comandos do RabbitMQ

#Verificar o status:

docker exec -it rabbitmq rabbitmqctl status

#Testar se o RabbitMQ está respondendo:

docker exec -it rabbitmq rabbitmq-diagnostics ping

#Listar usuários:

docker exec -it rabbitmq rabbitmqctl list_users

#Listar filas:

docker exec -it rabbitmq rabbitmqctl list_queues

#Listar nome e quantidade de mensagens:

docker exec -it rabbitmq rabbitmqctl list_queues name messages

#Listar mensagens prontas, não confirmadas e consumidores:

docker exec -it rabbitmq rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers

#Listar exchanges:

docker exec -it rabbitmq rabbitmqctl list_exchanges

#Listar virtual hosts:

docker exec -it rabbitmq rabbitmqctl list_vhosts

#Ver permissões do virtual host /:

docker exec -it rabbitmq rabbitmqctl list_permissions -p /

#Testar usuário e senha:

docker exec -it rabbitmq rabbitmqctl authenticate_user admin admin123

#Alterar a senha do usuário:

docker exec -it rabbitmq rabbitmqctl change_password admin admin123

#Conceder permissões:

docker exec -it rabbitmq rabbitmqctl set_permissions -p / admin ".*" ".*" ".*"
Volume do RabbitMQ

#Criar o volume manualmente:

docker volume create rabbitmq_data

#Listar volumes:

docker volume ls

#Inspecionar o volume:

docker volume inspect rabbitmq_data

#O Compose utiliza:

volumes:
  rabbitmq_data:
    external: true

Isso significa que o volume deve existir antes de subir o ambiente.

#Evite remover o volume:

docker volume rm rabbitmq_data

#Também evite:

docker volume prune

#e:

docker system prune --volumes

Esses comandos podem apagar os dados persistidos.

Remover e reconstruir containers

#Remover somente o container RabbitMQ, preservando o volume:

docker rm -f rabbitmq

Remover o Consumer:

docker rm -f consumer-rabbitmq

Remover o Producer:

docker rm -f producer-rabbitmq

#Remover o serviço Consumer pelo Compose:

docker compose rm -sf consumer

Reconstruir e subir novamente:

docker compose build --no-cache consumer
docker compose up -d consumer
Imagens Docker

#Listar imagens:

docker image ls

#Remover a imagem do Consumer:

docker image rm -f consumerrabbitmq:dev

#Remover a imagem do Producer:

docker image rm -f producerrabbitmq:dev

#Inspecionar o ENTRYPOINT:

docker image inspect consumerrabbitmq:dev --format '{{json .Config.Entrypoint}}'

#Resultado esperado:

["dotnet","Consumer.dll"]

#Para o Producer:

docker image inspect producerrabbitmq:dev --format '{{json .Config.Entrypoint}}'

#Resultado esperado:

["dotnet","Producer.dll"]

V#er os arquivos existentes dentro da imagem:

docker run --rm --entrypoint ls consumerrabbitmq:dev -la /app
docker run --rm --entrypoint ls producerrabbitmq:dev -la /app
Limpeza de compilação

#Apagar bin e obj do Consumer:

Remove-Item -Recurse -Force .\Consumer\bin -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force .\Consumer\obj -ErrorAction SilentlyContinue

#Apagar bin e obj do Producer:

Remove-Item -Recurse -Force .\Producer\bin -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force .\Producer\obj -ErrorAction SilentlyContinue

#Depois:

dotnet clean
dotnet restore
dotnet build
Localizar código antigo

#Listar todos os arquivos Program.cs:

Get-ChildItem -Recurse -Filter Program.cs |
    Select-Object FullName

#Exibir o conteúdo do Consumer:

Get-Content .\Consumer\Receiver.cs
Painel do RabbitMQ

#Acesso:

http://localhost:15672

#Credenciais:

Usuário: admin
Senha: admin123

#Fila utilizada:

BasicTest

#Porta usada pelas aplicações:

5672

#Porta da dashboard:

15672
Fluxo principal do projeto

#Primeiro suba RabbitMQ e Consumer:

docker compose up -d --build rabbitmq consumer

#Acompanhe o Consumer:

docker compose logs -f consumer

#Em outro terminal, execute o Producer:

docker compose run --rm producer

Digite uma mensagem e pressione Enter.

#Confira a fila:

docker exec -it rabbitmq rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers

#Para encerrar o ambiente:

docker compose down
```