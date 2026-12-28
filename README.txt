PREZAO FREE MONITOR - PROJETO FONTE

Este arquivo contém o projeto-fonte inicial em .NET MAUI/C# para Android.
Ele NÃO é um APK compilado.

Requisitos:
- Visual Studio com workload .NET MAUI
- .NET SDK compatível com o workload instalado
- Android SDK / Android build tools

Como abrir:
1. Extraia o ZIP.
2. Abra PrezaoFree.csproj no Visual Studio.
3. Restaure os pacotes e compile para Android.
4. Instale no seu aparelho de teste.
5. Ative manualmente o serviço Prezao Free Monitor em Configurações > Acessibilidade.

Limitações:
- O reconhecimento usa somente textos que o Android disponibiliza nos eventos de acessibilidade.
- Como canRetrieveWindowContent está desativado, o serviço não lê a árvore de interface.
- Portanto, pode não reconhecer a tela em alguns aparelhos/telas.
- Não automatiza cliques, visualizações, dispensas de anúncios ou recompensas.
- O identificador do pacote monitorado é br.com.mobicare.clarofree.

Este é um projeto inicial e precisa ser compilado e testado no ambiente Android antes de uso.
