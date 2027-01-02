namespace Game;

/// <summary>
/// One that goes by what happens to Samus: she tells it of each thing as it happens, on the update it does, and knows nothing of
/// what is made of it. The control schemes' armed state is one (<see cref="Schemes.Armament"/>, #5684), which finds her and sets itself;
/// the achievements are another (<see cref="Achievements.AchievementTracker"/>, #5971). She tells every one that follows her.
/// </summary>
/// <remarks>
/// These are told as they happen, and not with what the schemes are given of her as the next update is settled
/// (<see cref="Schemes.SamusSituation"/>): what they put away, the HUD, its sound and the cover of her arm cannon show gone on the same update.
/// Each has a plain answer, which is to make nothing of it: a follower writes only the ones it has something to say to.
/// </remarks>
public interface ISamusFollower
{
    /// <summary>She took nothing of what this update's item intents asked of her: she is in another's hands by the time she would, or looking through her scope.</summary>
    void RefusedItems()
    {
    }

    /// <summary>She fired <paramref name="weapon"/>, a shot that ended at once as much as one that flies.</summary>
    /// <param name="weapon">The weapon's name in her arsenal.</param>
    void Fired(string weapon)
    {
    }

    /// <summary>She used the last of <paramref name="amount"/>, or tried to use it with none left. What a crystal flash drains is not told of.</summary>
    /// <param name="amount">The count's name, one of her ammunition's.</param>
    void RanOut(string amount)
    {
    }

    /// <summary>A drain took the last of <paramref name="amount"/> from her, as Mother Brain's beam does.</summary>
    /// <param name="amount">The count's name, one of her ammunition's.</param>
    void DrainedOfLast(string amount)
    {
    }

    /// <summary>Her death's last pass of play is done.</summary>
    void SettledForDeath()
    {
    }

    /// <summary>
    /// Her body struck <paramref name="enemy"/> as an attack, and harmed or destroyed it: the power that made it one, as the
    /// screw attack, the speed booster's dash or a shinespark.
    /// </summary>
    /// <param name="power">The power's name, one of the hit kinds (<see cref="Data.HitKinds"/>).</param>
    /// <param name="enemy">What it struck, as the blow left it.</param>
    /// <param name="result">Whether it was destroyed at once or only hurt; one whose death comes later is hurt, its health emptied.</param>
    void StruckWithBody(string power, Engine.Actors.Enemy enemy, Engine.World.HitResult result)
    {
    }

    /// <summary>One of the echoes her shinespark sends off struck <paramref name="enemy"/>.</summary>
    /// <param name="enemy">What it struck, as the blow left it.</param>
    /// <param name="result">What the enemy made of it.</param>
    void EchoStruck(Engine.Actors.Enemy enemy, Engine.World.HitResult result)
    {
    }
}
