using System;
using System.Collections.Generic;

namespace PortfolioBaseball.Core
{
    public interface IGameState
    {
        void Enter(GameContext context);
        void Tick(GameContext context, float deltaTime);
        void Exit(GameContext context);
    }

    /// <summary>
    /// Allocation-free during normal state transitions.
    /// States are created once during composition and reused.
    /// </summary>
    public sealed class GameStateMachine
    {
        private readonly Dictionary<GameState, IGameState> _states;
        private readonly GameContext _context;
        private IGameState _current;

        public GameState CurrentId { get; private set; }

        public GameStateMachine(
            GameContext context,
            Dictionary<GameState, IGameState> states,
            GameState initial)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _states = states ?? throw new ArgumentNullException(nameof(states));
            Change(initial);
        }

        public void Tick(float deltaTime) => _current?.Tick(_context, deltaTime);

        public void Change(GameState next)
        {
            if (CurrentId == next && _current != null)
                return;

            _current?.Exit(_context);
            CurrentId = next;
            _current = _states[next];
            _current.Enter(_context);
        }
    }
}
