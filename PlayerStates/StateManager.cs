using System;
using System.Collections.Generic;
using Godot;

public class StateManager
{
	private readonly Stack<IState> _stateStack = [];

	public IState CurrentState => _stateStack.Count > 0 ? _stateStack.Peek() : null;

	private Player _player;

	private Queue<IState> _popQueue = [];
	private Queue<IState> _pushQueue = [];
	private Queue<IState> _switchQueue = [];

	public StateManager(Player player)
	{
		PushState(new IdleState(player));
		_player = player;
	}

	public void PushState(IState newState)
	{
		if (CurrentState != null && CurrentState.GetType() == newState.GetType()) return;

		CurrentState?.Pause();
		_stateStack.Push(newState);
		CurrentState?.Enter();
	}

	public void QueuePush(IState newState)
	{
		if (CurrentState != null && CurrentState.GetType() == newState.GetType()) return;

		_pushQueue.Enqueue(newState);
	}

	public void SwitchState(IState newState)
	{
		_popQueue.Enqueue(CurrentState);
		_switchQueue.Enqueue(newState);
	}

	/// <summary>
	/// Pops the current state at the top of the stack.
	/// </summary>
	public void PopState()
	{
		if (_stateStack.Count == 0) return;

		CurrentState.Exit();
		_stateStack.Pop();

		// Handle states queued for switch
		if (_switchQueue.Count > 0)
		{
			PushState(_switchQueue.Dequeue());
		}
		else
		{
			CurrentState?.Resume();
		}
	}

	/// <summary>
	/// Pops a particular state in the stack. Pops the state closest to the top of the stack.
	/// </summary>
	/// <param name="stateToPop">The state to pop.</param>
	public void PopState(IState stateToPop)
	{
		int stackCount = _stateStack.Count;
		
		if (stackCount == 0) return;

		Stack<IState> tempStack = [];

		// Go through stack and add states to a temporary stack until we find the state we are looking for then pop that.
		for (int i=0; i < stackCount; i++)
		{
			if (_stateStack.Peek().GetType() == stateToPop.GetType())
			{
				_stateStack.Peek().Exit();
				_stateStack.Pop();
				break;
			}
			else
			{
				tempStack.Push(_stateStack.Pop());
			}
		}

		// Return temporary stack states to the main stack.
		int tempCount = tempStack.Count;
		for (int i=0; i < tempCount; i++)
		{
			_stateStack.Push(tempStack.Pop());
		}
		
	}

	public void Update(double delta)
	{
		CurrentState?.Update(delta);

		// Pop any states queued
		if (_popQueue.Count > 0)
		{
			PopState();
			_popQueue.Dequeue();
		}

		// Push any states queued
		if (_pushQueue.Count > 0)
		{
			PushState(_pushQueue.Dequeue());
		}
	}

	public void QueuePop()
	{
		_popQueue.Enqueue(CurrentState);
	}

	/// <summary>
	/// Searches the stack for any states of a particular type and queues all of them to be popped.
	/// </summary>
	/// <param name="stateToPop">The type of the state to be popped.</param>
	public void PopAny(Type stateToPop)
	{
		foreach (var state in _stateStack)
		{
			if (state.GetType() == stateToPop)
			{
				_popQueue.Enqueue(state);
				GD.Print($"Queued {stateToPop} for popping.");
			}
		}
	}

	public void Reset()
	{
		while (_stateStack.Count > 0)
		{
			PopState();
		}

		PushState(new IdleState(_player));
	}

	public void PrintStacks()
	{
		GD.Print("State stack:");

		foreach (var item in _stateStack)
		{
			GD.Print($"Item {item}");
		}
		
		GD.Print($"Current state: {CurrentState}");
		GD.Print(" ");
	}
}
