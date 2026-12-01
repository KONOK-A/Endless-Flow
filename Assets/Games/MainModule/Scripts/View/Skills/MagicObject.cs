
using UnityEngine;
using XFGameFramework;
using Games.MainModule.Scripts.Utility;

public abstract class MagicObject : View
{
        public Rigidbody2D rigidBody;
        /// <summary>
        /// 当前运动方向
        /// </summary>
        protected Vector2 Direction;
        protected MagicSkillData MagicSkillData;
        protected bool IsMoving;
        protected float Speed;


        protected abstract int MagicID { get; }
        private MagicController MagicController => Module.LoadController<MagicController>();
        protected int Proficiency => MagicController.GetCurMagicItem(MagicID).proficiency + 1;

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            IsMoving = false;
            if (param[0] is MagicSkillData skillData)
            {
                MagicSkillData = skillData;
            }
        }

        public MagicObject SetScale(float scale)
        {
            transform.localScale = Vector3.one * scale;
            return this;
        }

        public override void Close()
        {
            this.Position2D(MagicTower.GlobalPos);
            base.Close();
        }

        private void FixedUpdate()
        {
            if (IsMoving)
            {
                rigidBody.linearVelocity = Direction * Speed;
            }
            else
            {
                if (rigidBody != null)
                {
                    if(rigidBody.bodyType == RigidbodyType2D.Static) return;
                    rigidBody.linearVelocity = Vector2.zero;
                }
            }
        }

        public virtual void TakeDamage(float damage) { }
        

        public virtual MagicObject SetMove(Vector2 dir, float speed)
        {
            IsMoving = true;
            Direction = dir.normalized;
            Speed = speed;
            return this;
        }

        public virtual MagicObject DisableMove()
        {
            IsMoving = false;
            return this;
        }
        
        
}
