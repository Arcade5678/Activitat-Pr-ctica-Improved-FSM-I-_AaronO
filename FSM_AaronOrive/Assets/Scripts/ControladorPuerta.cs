// ControladorPuerta.cs
using UnityEngine;
using UnityEngine.UI;

public class ControladorPuerta : Controller
{
    [Header("Configuración UI")]
    public Button toggleButton;

    [Header("Configuración de Movimiento")]
    public GameObject puertaGameObject;
    public Vector3 direccionApertura = Vector3.up;
    public float distanciaApertura = 2f;
    public float velocidadMovimiento = 2f;

    [Header("Configuración FSM")]
    public State estadoInicial;

    public bool IsOpen { get; set; }
    public bool IsOpening { get; set; }
    public bool IsClosing { get; set; }

    private bool buttonPressedThisFrame = false;
    private Vector3 posicionCerrada;
    private Vector3 posicionAbierta;
    private State currentState;

    private void Start()
    {

        if (puertaGameObject == null)
        {
            puertaGameObject = this.gameObject;
        }

        posicionCerrada = puertaGameObject.transform.position;
        posicionAbierta = posicionCerrada + direccionApertura.normalized * distanciaApertura;


        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(OnButtonClicked);
        }

        if (estadoInicial != null)
        {
            ChangeState(estadoInicial);
        }

    }

    public void OnButtonClicked()
    {
        buttonPressedThisFrame = true;
    }

    private void Update()
    {
        UpdateStateActions();
        EvaluateStateTransitions();
        buttonPressedThisFrame = false;
    }

    public override void UpdateStateActions()
    {
        if (currentState == null || currentState.actions == null) return;

        foreach (Action action in currentState.actions)
        {
            if (action != null)
            {
                action.Act(this);
            }
        }
    }

    public override void EvaluateStateTransitions()
    {
        if (currentState == null || currentState.transitions == null) return;

        State newState = null;

        for (int i = 0; i < currentState.transitions.Length && newState == null; i++)
        {
            Transition transition = currentState.transitions[i];
            if (transition != null && transition.decision != null)
            {
                if (transition.decision.Decide(this))
                {
                    newState = transition.trueState;
                }
                else
                {
                    newState = transition.falseState;
                }
            }
        }

        if (newState != null && newState != currentState)
        {
            ChangeState(newState);
        }
    }

    private void ChangeState(State newState)
    {
        if (newState == null) return;

        if (currentState != null && currentState.exitActions != null)
        {
            foreach (Action action in currentState.exitActions)
            {
                if (action != null) action.Act(this);
            }
        }

        State previousState = currentState;
        currentState = newState;

        if (currentState.enterActions != null)
        {
            foreach (Action action in currentState.enterActions)
            {
                if (action != null) action.Act(this);
            }
        }
    }

    public bool WasToggleButtonPressed()
    {
        return buttonPressedThisFrame;
    }

    public void CompleteOpening()
    {
        IsOpen = true;
        IsOpening = false;
        if (puertaGameObject != null)
            puertaGameObject.transform.position = posicionAbierta;
    }

    public void CompleteClosing()
    {
        IsOpen = false;
        IsClosing = false;
        if (puertaGameObject != null)
            puertaGameObject.transform.position = posicionCerrada;
    }

    public void StartOpening()
    {
        IsOpening = true;
        IsClosing = false;
        IsOpen = false;
    }

    public void StartClosing()
    {
        IsClosing = true;
        IsOpening = false;
        IsOpen = false;
    }

    public void MoverHaciaApertura()
    {
        if (puertaGameObject != null && IsOpening)
        {
            puertaGameObject.transform.position = Vector3.MoveTowards(
                puertaGameObject.transform.position,
                posicionAbierta,
                velocidadMovimiento * Time.deltaTime
            );

            if (Vector3.Distance(puertaGameObject.transform.position, posicionAbierta) < 0.01f)
            {
                CompleteOpening();
            }
        }
    }

    public void MoverHaciaCierre()
    {
        if (puertaGameObject != null && IsClosing)
        {
            puertaGameObject.transform.position = Vector3.MoveTowards(
                puertaGameObject.transform.position,
                posicionCerrada,
                velocidadMovimiento * Time.deltaTime
            );

            if (Vector3.Distance(puertaGameObject.transform.position, posicionCerrada) < 0.01f)
            {
                CompleteClosing();
            }
        }
    }
}