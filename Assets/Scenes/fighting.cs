using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class fighting : MonoBehaviour
{
    private enum BattleTurn
    {
        Player,
        Enemy
    }

    [SerializeField] private player playerscript;
    [SerializeField] private enemy enemyscript;
    [SerializeField] private int actionCost = 1;
    [SerializeField] private float playerActionDelay = 0.5f;
    [SerializeField] private float enemyActionDelay = 3f;
    [SerializeField] private Button normalAttackButton;
    [SerializeField] private Button skill1Button;

    [SerializeField] private BattleTurn currentTurn = BattleTurn.Player;
    private Coroutine playerTurnCoroutine;
    private Coroutine enemyTurnCoroutine;

    private void Start()
    {
        BeginPlayerTurn();
    }

    private void Update()
    {
        RefreshBattleButtons();
    }

    public void playerAttack()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (!playerscript.ConsumeAction(actionCost))
        {
            return;
        }

        StartPlayerAction(playerscript.NormalAttack, 0);
    }

    public void playerskill1()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (playerscript.CurrentMana < 25)
        {
            return;
        }

        if (!playerscript.ConsumeAction(actionCost))
        {
            return;
        }

        if (!playerscript.ConsumeMana(25))
        {
            return;
        }

        StartPlayerAction(playerscript.Skill1Attack, 25);
    }

    public void enemyAttack()
    {
        if (!CanEnemyAct())
        {
            return;
        }

        if (!enemyscript.ConsumeAction(actionCost))
        {
            return;
        }

        playerscript.TakeDamage(enemyscript.NormalAttack);
        EndTurn();
    }

    private bool CanPlayerAct()
    {
        return playerscript != null
            && enemyscript != null
            && currentTurn == BattleTurn.Player
            && !playerscript.IsDead
            && !enemyscript.IsDead
            && playerscript.CurrentActionValue >= actionCost;
    }

    private bool CanEnemyAct()
    {
        return playerscript != null
            && enemyscript != null
            && currentTurn == BattleTurn.Enemy
            && !playerscript.IsDead
            && !enemyscript.IsDead
            && enemyscript.CurrentActionValue >= actionCost;
    }

    private void BeginPlayerTurn()
    {
        if (playerscript == null || enemyscript == null || playerscript.IsDead || enemyscript.IsDead)
        {
            return;
        }

        currentTurn = BattleTurn.Player;
        playerscript.ResetActionValue();
        Debug.Log("玩家回合");
        RefreshBattleButtons();
    }

    private void BeginEnemyTurn()
    {
        if (playerscript == null || enemyscript == null || playerscript.IsDead || enemyscript.IsDead)
        {
            return;
        }

        currentTurn = BattleTurn.Enemy;
        enemyscript.ResetActionValue();
        Debug.Log("敌人回合");
        RefreshBattleButtons();

        if (enemyTurnCoroutine != null)
        {
            StopCoroutine(enemyTurnCoroutine);
        }

        enemyTurnCoroutine = StartCoroutine(EnemyTurnRoutine());
    }

    private void EndTurn()
    {
        if (playerscript == null || enemyscript == null || playerscript.IsDead || enemyscript.IsDead)
        {
            return;
        }

        if (currentTurn == BattleTurn.Player)
        {
            BeginEnemyTurn();
        }
        else
        {
            BeginPlayerTurn();
        }
    }

    private void RefreshBattleButtons()
    {
        if (normalAttackButton != null)
        {
            normalAttackButton.interactable = CanPlayerAct();
        }

        if (skill1Button != null)
        {
            skill1Button.interactable = CanPlayerAct() && playerscript != null && playerscript.CurrentMana >= 25;
        }
    }

    private void StartPlayerAction(int damage, int manaCost)
    {
        if (playerTurnCoroutine != null)
        {
            StopCoroutine(playerTurnCoroutine);
        }

        playerTurnCoroutine = StartCoroutine(PlayerTurnRoutine(damage, manaCost));
    }

    private IEnumerator PlayerTurnRoutine(int damage, int manaCost)
    {
        enemyscript.TakeDamage(damage);
        yield return new WaitForSeconds(playerActionDelay);
        playerTurnCoroutine = null;
        EndTurn();
    }

    private IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(enemyActionDelay);
        enemyTurnCoroutine = null;
        enemyAttack();
    }
}
