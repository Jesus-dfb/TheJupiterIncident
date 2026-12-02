const fs = require('fs');
const path = require('path');
const root = path.resolve(__dirname, '../..');
const sources = {};
for (const name of ['PlayerMovement','PlayerShield','PlayerShooting','EnemyShooting','BulletController'])
  sources[name] = fs.readFileSync(path.join(root, 'Assets/Scripts', name+'.cs'),'utf8').split(/\r?\n/);
function part(file, from, to, label) {
  const lines=sources[file];
  const start=typeof from==='number'?from-1:lines.findIndex(l=>l.includes(from));
  const end=typeof to==='number'?to-1:lines.findIndex((l,i)=>i>=start&&l.includes(to));
  if(start<0||end<start)throw Error('Missing source: '+file+' / '+from);
  const selected=lines.slice(start,end+1).map((text,i)=>({text,number:start+i+1})).filter(l=>l.text.trim()&&!l.text.trim().startsWith('//'));
  const indent=Math.min(...selected.map(l=>l.text.match(/^ */)[0].length));
  return {file:file+'.cs',label,range:`${start+1}-${end+1}`,lines:selected.map(l=>({...l,text:l.text.slice(indent)}))};
}
const slides=[
 {slug:'01-stabilizer',title:'STABILIZER',subtitle:'Hold SPACE to stop drifting while keeping manual aim.',accent:'#39D5E8',tag:'MOVEMENT / PRECISION',
  groups:[part('PlayerMovement','SetStabilizing(stabilize.IsPressed())','SetStabilizing(stabilize.IsPressed())','Read the input'),part('PlayerMovement','private void SetStabilizing(bool active)',82,'Lock and restore movement'),part('PlayerMovement','        ProcessRotation();','        ProcessShooting();','Still called in FixedUpdate')],
  notes:[['Read SPACE','IsPressed() checks whether the stabilizer input is held. FixedUpdate applies the movement state during physics updates.'],['Stop the drift','Changing state clears linear velocity. While stabilization is active, FixedUpdate keeps velocity at zero and stops the thruster.'],['Lock position, keep aiming','Gravity is disabled and position constraints are frozen. Rotation and shooting are still processed, so the player can aim and fire.'],['Restore the original setup','Releasing SPACE restores the previous gravity setting and position locks, preserving the current rotation constraints.']]},
 {slug:'02-shield-energy',title:'SHIELD / ENERGY',subtitle:'A limited resource: hold to defend, release to recharge.',accent:'#39D5E8',tag:'DEFENCE / RESOURCE MANAGEMENT',
  groups:[part('PlayerShield','        bool held = Held;',67,'Activation and depletion'),part('PlayerShield','        else if (!held)',77,'Recharge and HUD notification')],
  notes:[['Activate while held','Held reads the right mouse button. The shield needs charge and must not be waiting for the button to be released.'],['Consume the charge','Time.deltaTime drains one second of charge per second of gameplay. At zero charge, needsRelease prevents immediate reactivation.'],['Recharge after release','Recharging only runs while the button is released. rechargeWait delays recovery; Mathf.Min prevents exceeding maximum charge.'],['Update the visual and HUD','SetActive switches the shield effect. ShieldChanged sends the current charge, maximum charge and active state to the HUD.']]},
 {slug:'03-shield-protection',title:'SHIELD / PROTECTION',subtitle:'An active shield blocks projectiles and disables player fire.',accent:'#B69CFF',tag:'DEFENCE / COMBAT RULES',
  groups:[part('PlayerShield','    private bool Held =>','    public bool BlocksShooting =>','Shared shield state'),part('PlayerShooting',84,85,'Player fire gate inside CanShoot'),part('PlayerShield','    public bool TryBlockProjectile()','    public bool TryBlockProjectile()','Projectile protection query'),part('BulletController','        if (targetsPlayer && playerHealth != null)',86,'Enemy projectile collision')],
  notes:[['Use one shared rule','BlocksShooting checks that the shield can be used, then considers its active state or an eligible right-click held this frame.'],['Prevent simultaneous firing','CanShoot returns false while BlocksShooting is true. Checking the held input also covers shooting before the shield Update runs.'],['Apply damage conditionally','The enemy bullet queries TryBlockProjectile(). Damage only reaches PlayerHealth if no shield exists or the shield cannot block.'],['Protection has a scope','This check belongs to projectile collisions. The shield does not cancel contact damage or the instant death caused by explosive mines.']]},
 {slug:'04-enemy-fire-timing',title:'ENEMY FIRE / TIMING',subtitle:'Two firing points, one shared cooldown.',accent:'#FFBD73',tag:'ENEMIES / ATTACK PATTERN',
  groups:[part('EnemyShooting','    private void OnEnable()',39,'Initial delay'),part('EnemyShooting','    public bool CanShoot()',60,'Ready-to-fire check'),part('EnemyShooting','    public void Shoot()',72,'Fire the burst')],
  notes:[['Wait before the first shot','OnEnable schedules the first attack using initialDelay. This also resets the timer when an enemy is enabled again.'],['Check readiness','CanShoot requires an enabled component, an unpaused game, assigned references and an expired cooldown. Update calls Shoot repeatedly.'],['Support two launch points','The enemy always uses the first ShootPoint. It also fires from the second one when assigned and different from the first.'],['Share the cooldown','Both projectiles form one burst. nextShotTime schedules the next attack using fireInterval, clamped to at least 0.01 seconds.']]},
 {slug:'05-enemy-projectile',title:'ENEMY FIRE / PROJECTILE',subtitle:'Reuse the bullet, set its direction, then apply player damage.',accent:'#FFBD73',tag:'ENEMIES / PROJECTILE LIFECYCLE',
  groups:[part('EnemyShooting','        GameObject bullet = bulletPool.GetObjectFromPool(false);',78,'Reuse an inactive bullet'),part('EnemyShooting','        Vector3 shootDirection = spawnPoint.forward;',99,'Separate flight direction and appearance'),part('EnemyShooting','        body.useGravity = false;',110,'Launch in a straight line'),part('BulletController','        Invoke(nameof(DeactivateBullet), bulletLifeTime);','        Invoke(nameof(DeactivateBullet), bulletLifeTime);','Set the lifetime on activation')],
  notes:[['Reuse instead of recreating','The pool supplies an inactive bullet. Its position, appearance, owner and damage are prepared before activation starts its effects and lifetime.'],['Separate direction and rotation','ShootPoint.forward (the blue Z axis) sets the flight direction. bulletRotationOffset adjusts how the model looks without changing that direction.'],['Launch and target the player','Gravity is disabled and velocity equals direction times bulletSpeed. targetPlayer: true makes BulletController damage the player, subject to the shield check.'],['Return to the pool','A collision deactivates the bullet. If it hits nothing, its lifetime timer deactivates it instead. The inactive object can be reused for another shot.']]}
];
const anchors=[
 ['SetStabilizing(stabilize.IsPressed())','rb.linearVelocity = Vector3.zero','rb.useGravity = false','rb.constraints = (rb.constraints'],
 ['bool active = held','CurrentCharge = Mathf.Max','float rechargeTime','SetActive(active)'],
 ['public bool BlocksShooting','if (Time.timeScale','if (shield == null','if (targetsPlayer && playerHealth'],
 ['nextShotTime = Time.time + initialDelay','return isActiveAndEnabled','ShootFromPoint(bulletSpawnPoint);','nextShotTime = Time.time + Mathf'],
 ['GameObject bullet = bulletPool','Vector3 shootDirection','body.linearVelocity','Invoke(nameof']
];
slides.forEach((s,i)=>s.anchors=anchors[i]);
fs.writeFileSync(path.join(__dirname,'content.json'),JSON.stringify(slides,null,2));
let explanation='ROCKET BOOST — CODE EXPLANATIONS\r\n\r\nSelected excerpts from the actual Unity project. Comments and blank lines are omitted for readability; source line numbers are retained.\r\n\r\n';
for(const s of slides){explanation+=s.title+'\r\n'+s.subtitle+'\r\n\r\n';s.notes.forEach(([h,b],i)=>explanation+=`${i+1}. ${h}\r\n${b}\r\n\r\n`);for(const g of s.groups)explanation+=`${g.file}, lines ${g.range}: ${g.label}\r\n`;explanation+='\r\n---\r\n\r\n';}
fs.writeFileSync(path.join(__dirname,'English explanations.txt'),explanation);
console.log('Prepared '+slides.length+' source-based image layouts.');
