# Kawaii Sitting

3.0.0 · Ainda não lançado

Escolha entre 26 poses para o VRChat. Os conjuntos feminino e masculino têm 3 poses de cadeira e 6 de chão cada um. Ambos compartilham 8 poses para se deitar ou fazer uma reverência.

- [Página do produto na BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Histórico de alterações](CHANGELOG.md)

## Atualizar versões anteriores

1. Salve a cena atual, faça backup de todo o projeto do Unity e trabalhe em uma cópia.
2. Se você instalou a versão antiga diretamente no avatar, mantenha as configurações antigas por enquanto. Deixe o prefab de integração no lugar.
3. Se usar o Kawaii Posing, atualize-o primeiro para a versão 3.2.1 ou posterior pelo ALCOM ou VCC.
4. Importe o instalador conforme indicado abaixo. Em “Migrar da versão anterior”, confira o nome do produto e, se houver dados do avatar, o destino deles. A migração será interrompida se forem detectados arquivos adicionados ou modificados.
5. Somente com a sua autorização o instalador move `UserGeneratedData`, se existir, para `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` para proteger os dados. Em seguida, move a pasta antiga `Assets/UniSakiStudio/KawaiiSitting` e o arquivo `KawaiiSitting.meta` para a Lixeira e adiciona a nova versão. Se você cancelar, os dados antigos permanecerão intactos.

O prefab de integração antigo e o novo têm o mesmo GUID. As referências podem ficar indisponíveis temporariamente. Não sobrescreva cenas ou prefabs até que a instalação termine e as posições e referências originais sejam restauradas. Não adicione novamente um prefab já posicionado.

**Se instalou a versão antiga diretamente**, instale o pacote novo, clique com o botão direito no avatar em Hierarchy e escolha “Unisaki Studio” → “Adicionar Kawaii Sitting (feminino)” ou “Adicionar Kawaii Sitting (masculino)”. Antes do pré-cálculo, confira as configurações exibidas e confirme a remoção. Se cancelar, a ferramenta não será adicionada ao avatar.

A operação abrange as configurações antigas da camada Base, os menus e os parâmetros. O avatar recebe cópias dos menus e parâmetros necessários. Os arquivos originais são preservados.

Se já adicionou a nova ferramenta, você pode remover as configurações antigas no Inspector do avatar ou do Kawaii Sitting. Se outros produtos também usarem essas configurações, siga as instruções na tela sem remover tudo de uma vez.

## Instalação

1. Extraia o ZIP adquirido e importe `可愛い座りツール.unitypackage` no Unity. Siga as instruções para configurar a licença e os pacotes.
2. Em Hierarchy, clique com o botão direito no avatar e selecione “Adicionar Kawaii Sitting (feminino)” ou “Adicionar Kawaii Sitting (masculino)” em “Unisaki Studio”. Confira a prévia das poses no Inspector antes de enviar o avatar.

Atualize este produto e Unisaki Posing System juntos no ALCOM ou VCC.

Unisaki Posing System `^3.3.4`

Requisitos: Unity 2022.3, VRChat Avatars SDK 3.10.4 ou posterior, Modular Avatar 1.x desde 1.16.2 e NDMF 1.x desde 1.14.8. Atualize os pacotes necessários em conjunto com VCC ou ALCOM.

## Controles básicos no jogo

Em Expressions, escolha uma pose para cada posição (na cadeira, no chão e deitado). Mude a altura da cabeça para alternar entre elas. Também funciona em cadeiras sem a ação Sit.

| Menu | Poses |
| --- | --- |
| [Cadeira] Feminino | Sentado normal · Cruzar as pernas · De joelhos |
| [Chão] Feminino | Pernas cruzadas · Sobre os calcanhares · Pernas esticadas · Joelhos ao alto · Um joelho levantado · Sentado em W |
| [Cadeira] Masculino | Sentado normal · Cruzar as pernas · De joelhos |
| [Chão] Masculino | Pernas cruzadas · Sobre os calcanhares · Pernas esticadas · Joelhos ao alto · Um joelho levantado · Tornozelos cruzados |
| Poses para dormir | Prostração · Reverência de joelhos · De costas · Deitado, pernas cruzadas · Em estrela · De bruços · Braço como travesseiro D · Braço como travesseiro E |

Você pode alternar a fixação da cabeça, dos braços e dos pés para ajustar as partes que acompanham seus movimentos. Com Fixar pés, dá para mexer a cabeça enquanto o lado dos pés mantém a pose. Se quiser espelhar uma pose ou ajustar a altura dela, ative antes as funções correspondentes no Unity.

## Onde configurar

| Aba | Principais configurações |
| --- | --- |
| Funções | Adição de funções ao menu no jogo, Modo foto, respiração, imagens dos ícones e verificação do consumo de parâmetros |
| Poses | Poses a usar, busca, adição, reordenação, prévia e ajuste de animação |
| Configuração do avatar | Correção do corpo, importação da postura original e de movimentos próprios, predefinições |

Ative as funções necessárias antes de enviar o avatar. Os itens com «Abrir configurações» podem exibir configurações detalhadas logo abaixo.

## Idioma de apresentação e documentos offline

Escolha o idioma em «Language / 言語», no topo do Inspector. Uma única escolha aplica-se ao Inspector e aos menus VRChat gerados. Envie novamente o avatar para mudar o idioma dentro do jogo.

Sem escolha explícita, é usado o idioma do computador; idiomas não suportados utilizam inglês. São suportados Windows, macOS e Linux. A última escolha é salva em EditorPrefs e reutilizada em outros projetos do mesmo usuário do sistema neste computador. Todas as ferramentas de poses e todos os avatares usam o mesmo idioma. Alterá-lo no Inspector de qualquer ferramenta atualiza a preferência compartilhada; as escolhas de idioma por avatar são ignoradas. Não existe sincronização com outros computadores. O armazenamento da licença não é alterado. O botão de idioma aparece apenas na confirmação inicial da instalação quando não há um idioma salvo. As alterações posteriores são feitas no Inspector.

[🌐](../index.html)

## Conferir e ajustar as poses

Com «Prévia», disponível em cada pose de «Poses», você pode exibir a postura na Scene. Ao abrir «Ajuste de animação», é possível ajustar a orientação do corpo e as articulações durante a prévia e salvar o resultado.

A busca por nome de pose, a adição de várias animações e a alteração da ordem também são feitas em «Poses». Desative ou exclua as poses desnecessárias.

A prévia rápida não executa a compilação de MA e NDMF; por isso, confira também o estado final, incluindo roupas e outros sistemas, depois de compilar o avatar.

### Ajuste às proporções

Pode utilizar a automação incluída, mas nem todas as poses precisam de IK. Ativar ajuste automático dos membros controla tudo; Ativar IK para esta pose controla individualmente.

Incorporar IK aos ajustes escreve o resultado atual em uma nova animação e desativa IK na pose. Depois pode aperfeiçoar manualmente. Exige ajuste global e da pose ativos e regras aplicáveis.

### Imagens dos ícones das poses

Ao ativar «Gerar ícones das poses», em «Funções», você pode adicionar imagens das poses ao menu no jogo. A compilação leva mais tempo por causa da geração das imagens. Para reduzir o tamanho, ative «Reduzir tamanho dos ícones». Para Android, os ícones das poses não são gerados.

### Altura pés e Altura chão

Ao ativar os itens desejados em «Funções > Funções do menu» no Unity, eles são adicionados ao menu «Configurações» do VRChat.

- **Altura pés**: ajusta a altura do lado dos pés, mantendo a posição da cabeça. Use quando os pés afundam no chão ou ficam flutuando, ou para igualar a altura com a da outra pessoa.
- **Altura chão**: move o corpo inteiro, incluindo a cabeça, para cima e para baixo. 50% é a altura original, 0% corresponde a 3m abaixo e 100% a 3m acima. Para voltar à altura original, retorne a um valor próximo de 50%.

### Modo foto

Você pode mover seu avatar para um lugar onde consiga vê-lo, ajustar a direção e tirar fotos.

1. No Unity, ative «Funções > Funções do menu > Modo foto».
2. No VRChat, abra «Modo foto» e escolha a pose desejada em «Escolher pose».
3. Com «Distância», mova o avatar para a frente em até 3m. Com uma distância maior que 0, o avatar fica voltado para você.
4. Gire-o com «Direção» e, quando a posição estiver definida, ative «Fixar pés» se necessário. Os pés não são fixados automaticamente no início, então você pode ajustar a posição antes de fixá-los.
5. Quando terminar de fotografar, pressione «Sair da foto». A distância e a direção são restauradas e a fixação dos pés é desativada.

Se você adicionou «Sem gestos» ao menu, também pode mudar o formato das mãos dentro do Modo foto.

Se você alterar a posição e a direção apenas na sua tela, os parâmetros sincronizados do Modo foto não são usados. Para mostrar a mesma posição e direção às outras pessoas, ative «Funções > Funções práticas > Sincronizar Modo foto» no Unity.

Se a sua cabeça ficar oculta ao se aproximar e atrapalhar as fotos, ative «Manter cabeça visível no Modo foto». A opção vale para a sua tela durante as fotos e, ao terminar, a exibição volta ao normal.

### Espelhar e Sem gestos

- **Espelhar**: ative «Funções > Funções do menu > Espelhar» e, no menu do VRChat, troque a esquerda e a direita da pose.
- **Sem gestos**: ative «Funções > Funções do menu > Sem gestos». Quando ativado no VRChat, o formato dos dedos definido na pose é mantido mesmo ao apertar os controles.

### Reduzir a deformação da pose causada pela rotação da cabeça

Ative «Funções > Funções práticas > Reduzir deformação por rotação da cabeça». Use quando, ao desativar Fixar cabeça, a postura do corpo se deforma porque a orientação do pescoço é diferente da pose original.

## Pré-cálculo

Ao salvar com «Atualizar pré-cálculo» os menus e as animações gerados, eles são reaproveitados na compilação do avatar, o que deixa o processo mais rápido. Mesmo sem pré-cálculo, os dados necessários são gerados durante a compilação normal.

Depois de alterar poses ou funções, consulte «Verificar configurações» no Inspector e, se você usa o pré-cálculo, atualize-o. Ocultar um aviso não atualiza o resultado gerado.

## Notas de utilização

- Fixação com rastreamento de corpo inteiro não suportada.
- Proporções, roupa e alterações podem requerer ajustes.
- Base especial ou outros sistemas podem falhar na integração. Verifique Configuração do avatar > Integrar bloqueios de rastreamento com outras ferramentas.
- Movimento/rotação do Modo foto e altura do chão também corrigem movimentos padrão/próprios sem pose. Verifique vista e substituições no cliente VRChat.
- Supressão do balanço padrão só afeta repouso normal, não todas as causas.

Comunique versões do produto, sistema comum, Unity, VRChat SDK, Modular Avatar e NDMF, avatar utilizado, passos de reprodução e erros da Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Termos de uso

Use este produto somente depois de aceitar os termos de uso, elaborados com a licença VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
