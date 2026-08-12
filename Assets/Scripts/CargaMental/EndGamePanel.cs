using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

namespace CargaMental {
    public class EndGamePanel : MonoBehaviour {

        [SerializeField] private TextMeshProUGUI _diagnosticTitle;
        [SerializeField] private TextMeshProUGUI _diagnosticText;

        /*
            Sobrecarregado
            Resolver ≥ 50% · Compartilhar ≤ 15% · Ignorar ≤ 15%
            O jogador assumiu a maioria das situações como responsabilidade própria, delegou pouco e
            descartou quase nada. Feedback: "Você carrega mais do que precisa. Nem tudo depende só
            de você."

            Procrastinador
            Pausar + Ignorar ≥ 60% · Resolver ≤ 20%
            A maior parte das situações foi adiada ou evitada, incluindo itens que pediam ação direta.
            Feedback: "Você adia muito. Algumas coisas pedem ação antes que fiquem maiores."

            Bom de Rede
            Compartilhar ≥ 40% · Resolver entre 20% e 40% · Ignorar ≤ 20%
            O jogador reconheceu o valor do apoio coletivo e usou bem a divisão de responsabilidades.
            Feedback: "Você sabe pedir ajuda. Isso é força, não fraqueza."

            Equilibrado
            Nenhuma mochila ultrapassa 40% · Nenhuma mochila fica abaixo de 15%
            Distribuição saudável entre as quatro opções, sem extremos em nenhuma direção. É o único
            perfil que exige equilíbrio em todas as mochilas simultaneamente. Feedback: "Você sabe o que
            é seu e o que não é. Isso é saúde mental em ação."

            Filtrador
            Ignorar ≥ 40% · Resolver entre 20% e 35% · Pausar ≤ 20%
            O jogador descartou estrategicamente a maior parte das situações, mantendo foco no que
            considerou essencial. Feedback: "Você filtra bem o ruído. Só tome cuidado para não ignorar o
            que importa."

            Regra de desempate
            Quando os percentuais do jogador se encaixarem em mais de um perfil ao mesmo tempo, a
            ordem de prioridade para desempate é: Equilibrado → Sobrecarregado → Bom de Rede →
            Filtrador → Procrastinador. O Equilibrado sempre tem prioridade por ser o resultado mais
            raro e preciso. O Procrastinador é o último porque seus critérios são os mais amplos.
         */


        private bool IsOverwhelmed(Dictionary<BackpackType, float> percentages) {
            return percentages[BackpackType.Resolver] >= 50f &&
                    percentages[BackpackType.Compartilhar] <= 15f &&
                    percentages[BackpackType.Ignorar] <= 15f;
        }
        private bool IsProcrastinator(Dictionary<BackpackType, float> percentages) {
            return percentages[BackpackType.Pausar] + percentages[BackpackType.Ignorar] >= 60f &&
                    percentages[BackpackType.Resolver] <= 20f;
        }
        private bool IsNetworked(Dictionary<BackpackType, float> percentages) {
            return percentages[BackpackType.Compartilhar] >= 40f &&
                    percentages[BackpackType.Resolver] >= 20f &&
                    percentages[BackpackType.Resolver] <= 40f &&
                    percentages[BackpackType.Ignorar] <= 20f;
        }
        private bool IsBalanced(Dictionary<BackpackType, float> percentages) {
            foreach ( var backpack in percentages ) {
                if ( backpack.Value >= 40f )
                    return false;
                if ( backpack.Value <= 15f )
                    return false;
            }
            return true;
        }
        private bool IsFiltrator(Dictionary<BackpackType, float> percentages) {
            return percentages[BackpackType.Pausar] <= 20f &&
                    percentages[BackpackType.Resolver] >= 20f &&
                    percentages[BackpackType.Resolver] <= 35f &&
                    percentages[BackpackType.Ignorar] >= 40f;
        }


        public void SetScore(Dictionary<BackpackType, int> distribution) {
            
            int totalBackpacks = 0;
            foreach ( int count in distribution.Values ) {
                totalBackpacks += count;
            }

            Dictionary<BackpackType, float> percentages = new Dictionary<BackpackType, float>();
            foreach ( var kvp in distribution ) {
                float percentage = (float)kvp.Value / totalBackpacks * 100f;
                percentages[kvp.Key] = percentage;
            }

            //Equilibrado → Sobrecarregado → Bom de Rede → Filtrador → Procrastinador
            if (IsBalanced(percentages) ) {
                _diagnosticTitle.text = "Equilibrado";
                _diagnosticText.text = "Você sabe o que é seu e o que não é. Isso é saúde mental em ação.";
            } else if ( IsOverwhelmed(percentages) ) {
                _diagnosticTitle.text = "Sobrecarregado";
                _diagnosticText.text = "Você carrega mais do que precisa. Nem tudo depende só de você.";
            } else if ( IsNetworked(percentages) ) {
                _diagnosticTitle.text = "Bom de Rede";
                _diagnosticText.text = "Você sabe pedir ajuda. Isso é força, não fraqueza.";
            } else if ( IsFiltrator(percentages) ) {
                _diagnosticTitle.text = "Filtrador";
                _diagnosticText.text = "Você filtra bem o ruído. Só tome cuidado para não ignorar o que importa.";
            } else if ( IsProcrastinator(percentages) ) {
                _diagnosticTitle.text = "Procrastinador";
                _diagnosticText.text = "Você adia muito. Algumas coisas pedem ação antes que fiquem maiores.";
            } else {
                _diagnosticTitle.text = "Em Construção";
                _diagnosticText.text = "Você é adaptável, seu jeito de lidar com a carga mental ainda está se definindo";
            }
        }
    }
}
