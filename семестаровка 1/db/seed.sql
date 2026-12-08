--
-- PostgreSQL database dump
--



-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Data for Name: cards; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.cards VALUES (1, 'resurrected-rider', '复活的骑兵', '嘲讽，复生', 2, 1, 1, 'assets/cards/resurrected-rider.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (2, 'festering-gnoll', '腐皮豺狼人', '在本场战斗中，每有一个友方随从死亡，便拥有 +1 攻击力', 1, 4, 1, 'assets/cards/festering-gnoll.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (3, 'harmless-skeleton', '无害的骨颅', '亡语，召唤两个 1/1 的骷髅', 1, 1, 1, 'assets/cards/harmless-skeleton.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (4, 'rage-weaver', '愤怒编织者', '在你使用一张恶魔牌后，对你的英雄造成 1 点伤害并获得 +2/+2', 1, 3, 1, 'assets/cards/rage-weaver.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (5, 'southsea-busker', '南海卖艺者', '战吼，下回合获得 1 枚铸币', 3, 1, 1, 'assets/cards/southsea-busker.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (6, 'gold-medalist', '夺金健将', '圣盾。战吼，使本随从变为金色', 1, 1, 1, 'assets/cards/gold-medalist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (7, 'hypnotic-robot', '催眠机器人', '磁力。在你的回合结束时，获得 +1 生命值', 2, 2, 1, 'assets/cards/hypnotic-robot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (9, 'glimmer-guardian', '微光护卫者', '进击，获得 +2 攻击力', 1, 4, 1, 'assets/cards/glimmer-guardian.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (10, 'crimson-survivor-drake', '血色幸存飞龙', '一旦本随从的攻击力达到 6 点，获得圣盾', 3, 3, 1, 'assets/cards/crimson-survivor-drake.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (11, 'buzzing-vermin', '嗡鸣害虫', '嘲讽。亡语，召唤一只 2/2 的甲虫', 1, 1, 1, 'assets/cards/buzzing-vermin.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (12, 'fluttering-bat', '翩飞蝙蝠', '进击，召唤一只 1/1 的野兽', 1, 4, 1, 'assets/cards/fluttering-bat.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (13, 'razorfen-geomancer', '剃刀沼泽地卜师', '战吼，获取 2 张鲜血宝石', 2, 1, 1, 'assets/cards/razorfen-geomancer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (14, 'tusked-camper', '獠牙露营者', '进击，本随从对自身使用一张鲜血宝石', 2, 3, 1, 'assets/cards/tusked-camper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (15, 'bubble-gunner', '气泡枪手', '战吼，获得一个随机额外关键词', 2, 3, 1, 'assets/cards/bubble-gunner.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (16, 'scrappy-scout', '好斗的斥候', '战斗开始时：如果本随从在你的手牌中，召唤一个它的复制', 3, 3, 1, 'assets/cards/scrappy-scout.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (17, 'bursting-hurricane', '爆裂飓风', '圣盾，风怒', 2, 1, 1, 'assets/cards/bursting-hurricane.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (18, 'dune-native', '沙丘土著', '战吼：使酒馆中的元素在本局对战中获 得 +1/+1', 3, 3, 1, 'assets/cards/dune-native.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (19, 'eternal-knight', '永恒骑士', '在本局对战中，每有一个友方永恒骑士死亡，便拥有 +4/+2（无论本随从在哪）', 4, 2, 2, 'assets/cards/eternal-knight.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (20, 'deathly-nerubian', '死亡群居蛛魔', '战吼，在本局对战中，你的亡灵拥有 +1 攻击力（无论它们在哪）', 1, 4, 2, 'assets/cards/deathly-nerubian.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (21, 'crimson-skeleton', '血色骷髅', '复生。亡语，使一个友方亡灵获得 +1/+2', 2, 1, 2, 'assets/cards/crimson-skeleton.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (22, 'mind-muck', '心灵泥魔', '战吼，选择一个友方恶魔，使其吞食酒馆中的一个随从，获得其属性值', 3, 2, 2, 'assets/cards/mind-muck.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (23, 'soul-retriever', '灵魂回溯者', '在你的英雄受到伤害后，回溯该伤害并使本随从获得 +2 生命值', 4, 2, 2, 'assets/cards/soul-retriever.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (24, 'lab-assistant', '实验室助理', '战吼，在你的下 3 次刷新中各添加一个恶魔饲料', 3, 4, 2, 'assets/cards/lab-assistant.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (25, 'surfing-sylvan', '冲浪的希尔梵', '在你的回合结束时，使相邻的随从获得 +1 攻击力。每有一个友方金色随从，重复一次', 1, 2, 2, 'assets/cards/surfing-sylvan.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (26, 'rustwater-bomber', '锈水爆破手', '战吼，获取一张上锁宝箱。如果你已有宝箱，改为使其提前 1 回合打开', 3, 2, 2, 'assets/cards/rustwater-bomber.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (27, 'clever-shipwrecked-pirate', '机智的船难海盗', '发动（2），发现一张酒馆法术牌', 2, 3, 2, 'assets/cards/clever-shipwrecked-pirate.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (28, 'gnome-interpreter', '机械侏儒解译者', '每当你使用或磁力吸附一个机械时，使其获得 +3/+1', 3, 1, 2, 'assets/cards/gnome-interpreter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (29, 'red-amplifier', '红色扩音机', '磁力。本随从第一次被使用或磁力吸附时，你的扩音机在本局对战中拥有 +3 攻击力（无论它们在哪）', 3, 1, 2, 'assets/cards/red-amplifier.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (30, 'blue-amplifier', '蓝色扩音机', '磁力。本随从第一次被使用或磁力吸附时，你的扩音机在本局对战中拥有 +3 生命值（无论它们在哪）', 1, 3, 2, 'assets/cards/blue-amplifier.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (31, 'green-amplifier', '绿色扩音机', '磁力。本随从第一次被使用或磁力吸附时，你的扩音机在本局对战中拥有 +1/+1（无论它们在哪）', 3, 3, 2, 'assets/cards/green-amplifier.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (32, 'bronze-warden', '青铜守卫', '圣盾，复生', 2, 1, 2, 'assets/cards/bronze-warden.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (33, 'tyrygosa', '泰蕾苟萨', '本随从可永久保留战斗阶段获得的额外关键词和属性值', 4, 4, 2, 'assets/cards/tyrygosa.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (34, 'synth-shaper', '电音合成师', '战吼，战斗开始时，使你的其他龙获得 +1/+1', 3, 4, 2, 'assets/cards/synth-shaper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (35, 'humming-bird', '哼鸣蜂鸟', '战斗开始时，在本场战斗的剩余时间内，你的野兽拥有 +1 攻击力', 1, 4, 2, 'assets/cards/humming-bird.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (36, 'forest-worm', '森林游虫', '战吼，在本局对战中，你的甲虫拥有 +2/+1。亡语，召唤一只 2/2 的甲虫', 1, 1, 2, 'assets/cards/forest-worm.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (37, 'deep-sea-lionfish', '深潜狮子鱼', '发动（2），选择酒馆中的一张牌，将其替换为鱼饵并使你最左边的野兽攻击该鱼饵', 3, 4, 2, 'assets/cards/deep-sea-lionfish.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (38, 'roadhog-quilboar', '路霸野猪人', '进击，获取一张鲜血宝石', 2, 4, 2, 'assets/cards/roadhog-quilboar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (39, 'generous-geomancer', '大方的地卜师', '亡语，你和你的队友各获取一张鲜血宝石', 1, 1, 2, 'assets/cards/generous-geomancer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (40, 'pit-miner', '坑谷矿工', '抉择：获取 2 张鲜血宝石；或者获取一张宝石特训', 2, 2, 2, 'assets/cards/pit-miner.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (41, 'startled-tuskboar', '惊异长牙猪', '每当另一个友方随从攻击，本随从对其使用一张鲜血宝石', 2, 5, 2, 'assets/cards/startled-tuskboar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (42, 'tad', '塔德', '当你出售本随从时，随机获取一张鱼人牌', 2, 2, 2, 'assets/cards/tad.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (43, 'morlacles', '摩拉克力斯', '每当本随从消灭一个随从时，使你手牌中的一张随从牌获得 +3/+3', 5, 3, 2, 'assets/cards/morlacles.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (128, 'tavern-cyclone', '酒馆旋风', '战吼：随机获取一张元素牌', 2, 2, 4, 'assets/cards/tavern-cyclone.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (44, 'hungry-winterfin-murloc', '巨饿冬鳍鱼人', '嘲讽。每当本随从受到伤害，使你手牌中的一张随从牌获得 +2/+1', 2, 6, 2, 'assets/cards/hungry-winterfin-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (45, 'vendor-elemental', '商贩元素', '当你出售本随从时，获取一张 3/3 的元素牌', 3, 3, 2, 'assets/cards/vendor-elemental.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (46, 'fire-pitcher', '火焰投球手', '当你出售本随从时，使你的随从获得 +1 攻击力。提升你此后投球手的效果', 4, 3, 2, 'assets/cards/fire-pitcher.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (47, 'gathering-storm', '聚积风暴', '当你出售本随从时，你的队友会获得 1 枚铸币。（每回合都会提升！）', 5, 1, 2, 'assets/cards/gathering-storm.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (48, 'ice-pitcher', '冰雪投球手', '当你出售本随从时，使你的随从获得 +1 生命值。提升你此后投球手的效果', 3, 4, 2, 'assets/cards/ice-pitcher.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (49, 'handless-forsaken', '断手被遗忘者', '亡语，召唤一只 2/1 并具有复生的手', 2, 1, 3, 'assets/cards/handless-forsaken.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (50, 'mummy-crafter', '木乃伊工匠', '亡语，使一个不同的友方亡灵获得复生', 5, 2, 3, 'assets/cards/mummy-crafter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (51, 'remains-keeper', '遗骸看管者', '亡语，召唤三个 1/1 的骷髅', 3, 3, 3, 'assets/cards/remains-keeper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (52, 'dancing-prince-malchezaar', '舞蹈王子玛克扎尔', '每回合中，有两次刷新会消耗生命值，而非铸币。（还剩 2 次！）', 4, 3, 3, 'assets/cards/dancing-prince-malchezaar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (53, 'devout-satyr-summoner', '虔诚的萨特唤魔者', '在另一个友方恶魔造成伤害后，永久获得 +2/+2', 4, 4, 3, 'assets/cards/devout-satyr-summoner.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (54, 'trapped-bell-demon', '受困的钟舌恶魔', '亡语，在你的下 3 次刷新中各添加一个恶魔饲料', 2, 2, 3, 'assets/cards/trapped-bell-demon.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (55, 'time-captain-hooktail', '时空船长钩尾', '每当你施放一个酒馆法术，使你的随从获得 +1 攻击力', 1, 4, 3, 'assets/cards/time-captain-hooktail.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (56, 'robbery-accomplice', '打劫共犯', '在你的回合开始时，你和你的队友各获得 1 枚铸币', 2, 2, 3, 'assets/cards/robbery-accomplice.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (57, 'motor-mate', '摩托水手', '亡语，你的队伍升级酒馆所需的铸币减少（1）枚', 6, 3, 3, 'assets/cards/motor-mate.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (58, 'azshara-blademaster', '艾萨拉的刀客', '战吼，在本局对战中，你的酒馆法术使随从额外获得 +1 攻击力', 6, 4, 3, 'assets/cards/azshara-blademaster.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (59, 'shackled-mutineer', '铐住的哗变者', '亡语，获取一张上锁宝箱。如果你已有宝箱，改为使其提前 1 回合打开', 6, 3, 3, 'assets/cards/shackled-mutineer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (60, 'treasure-parrot', '财宝鹦鹉', '一旦本随从造成 35 点伤害，获取一张点金之触。（还剩 35 点！）', 5, 5, 3, 'assets/cards/treasure-parrot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (61, 'greedy-swindler', '贪婪的诈骗犯', '如果本随从为金色，当你出售本随从时，发现一个等级 7 的随从', 7, 7, 3, 'assets/cards/greedy-swindler.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (62, 'noisy-module', '吵吵模组', '磁力，圣盾，嘲讽', 2, 4, 3, 'assets/cards/noisy-module.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (63, 'accordion-robot', '手风琴机器人', '磁力。在你的回合开始时，获得 1 枚铸币', 3, 3, 3, 'assets/cards/accordion-robot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (64, 'prosthetic-hand', '义肢假手', '磁力。复生。可以磁力吸附在机械或亡灵上', 3, 1, 3, 'assets/cards/prosthetic-hand.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (65, 'auto-accelerator', '自动加速机', '战吼，随机获取一张磁力扩音机', 3, 3, 3, 'assets/cards/auto-accelerator.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (66, 'ironhide-defender', '铁血防御机', '当本随从拥有圣盾时，拥有嘲讽。复仇（3），获得圣盾', 5, 4, 3, 'assets/cards/ironhide-defender.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (67, 'rescue-robot', '救援机器人', '嘲讽。亡语，获取一张维修作业', 2, 1, 3, 'assets/cards/rescue-robot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (68, 'amber-warden', '琥珀卫士', '嘲讽。战斗开始时，使另一条友方的龙获得 +2/+2 和圣盾', 3, 2, 3, 'assets/cards/amber-warden.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (69, 'dragonkin-broodkeeper', '护雏的龙希尔', '在你的回合结束时，使你的队友的随从获得 +1 攻击力', 4, 3, 3, 'assets/cards/dragonkin-broodkeeper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (70, 'roaring-recruiter', '咆哮募兵龙', '每当另一条友方的龙攻击时，使其获得 +3/+1', 2, 8, 3, 'assets/cards/roaring-recruiter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (71, 'blue-whelp', '蓝色雏龙', '进击，在本局对战中，你的酒馆法术使随从额外获得 +1 生命值', 1, 5, 3, 'assets/cards/blue-whelp.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (72, 'hired-mount', '受雇坐骑', '发动（2），随机获取一张多彩幼龙', 3, 5, 3, 'assets/cards/hired-mount.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (73, 'shifting-beetle', '机变甲虫', '抉择：使一只野兽获得 +1/+1 和复生；或者 +4 攻击力和风怒', 3, 1, 3, 'assets/cards/shifting-beetle.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (74, 'tasty-lobster', '美味龙虾', '亡语，随机使一只友方野兽获得 +2/+1。提升你此后美味龙虾的效果', 2, 1, 3, 'assets/cards/tasty-lobster.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (75, 'wolf-pup', '狼宝宝', '进击，使你的其他随从获得 +4/+1', 3, 6, 3, 'assets/cards/wolf-pup.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (76, 'wounded-bandit', '重伤的强盗', '发动（0），弃掉一张牌以获取 3 张鲜血宝石', 3, 3, 3, 'assets/cards/wounded-bandit.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (77, 'fearless-feaster', '无畏的食客', '抉择：在本局对战中，你的鲜血宝石使随从额外获得 +1/+1；或者获取 4 张鲜血宝石', 2, 4, 3, 'assets/cards/fearless-feaster.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (78, 'thorn-pathfinder', '刺棘开拓者', '每回合中有一张抉择牌可以同时拥有两种效果。（还剩 1 张！）', 4, 5, 3, 'assets/cards/thorn-pathfinder.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (79, 'workout-boar', '健身搏猪', '在你的回合结束时，获取一张宝石特训', 4, 4, 3, 'assets/cards/workout-boar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (80, 'trench-fighter', '堑壕斗士', '在你的回合结束时，获取一张查抄宝石', 3, 3, 3, 'assets/cards/trench-fighter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (81, 'cunning-infiltrator', '狡猾的渗透者', '抉择：获得 2 次免费的刷新；或者获取 3 张鲜血宝石', 4, 5, 3, 'assets/cards/cunning-infiltrator.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (82, 'mudflat-jumper', '滩涂跳跳鱼', '在本随从被传递后，获得 +4/+4', 4, 4, 3, 'assets/cards/mudflat-jumper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (83, 'ravenous-forager', '凶饿的觅食者', '战斗开始时：当你有空位时，召唤你手牌中攻击力最高的鱼人，其登场仅限本场战斗', 4, 5, 3, 'assets/cards/ravenous-forager.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (84, 'shallowfin-arcanist', '浅鳍秘法师', '当你出售本随从时，你的酒馆法术在本局对战中使随从额外获得 +1/+1', 4, 4, 3, 'assets/cards/shallowfin-arcanist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (85, 'benthic-broodkeeper', '底栖饲育者', '在你的回合结束时，你和你的队友各随机获取一张等级 1 的牌', 3, 4, 3, 'assets/cards/benthic-broodkeeper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (86, 'wildfire-elemental', '野火元素', '在本随从攻击并消灭一个随从后，对一个相邻的敌人造成超过目标生命值的伤害', 6, 3, 3, 'assets/cards/wildfire-elemental.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (87, 'juvenile-tide', '幼体水波', '亡语：在本局对战中，在酒馆刷新后，使酒馆中一个随机随从获得 +4/+4', 5, 1, 3, 'assets/cards/juvenile-tide.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (88, 'friendly-fiend', '友善的恶鬼', '亡语，在本局对战中，你酒馆法术使随从额外获得 +1 攻击力', 6, 3, 4, 'assets/cards/friendly-fiend.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (89, 'maw-caster', '噬渊施法者', '战吼，消灭一个友方亡灵以发现一张亡灵牌', 4, 5, 4, 'assets/cards/maw-caster.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (90, 'plague-walker', '疫病行尸', '亡语，在本局对战中，你的亡灵拥有 +2 攻击力，无论它们在哪。如果在战斗之外触发，改为 +4', 4, 2, 4, 'assets/cards/plague-walker.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (91, 'deathbell-necromancer', '丧钟死灵', '发动（1），使一个不同的友方亡灵获得复生，然后消灭该亡灵以获得 +4/+4', 3, 6, 4, 'assets/cards/deathbell-necromancer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (92, 'bizarre-percussionist', '奇瑰打击乐手', '战吼，发现一张恶魔牌，对你的英雄造成等同于其等级的伤害', 4, 4, 4, 'assets/cards/bizarre-percussionist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (93, 'ashen-corruptor', '灰烬腐蚀者', '在你的英雄受到伤害后，回溯该伤害并使酒馆中的随从在本回合中获得 +1/+2', 4, 8, 4, 'assets/cards/ashen-corruptor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (94, 'fel-flame-executor', '魔焰执行者', '在你的回合结束时，吞食酒馆中生命值最高的随从以获得其属性值', 4, 5, 4, 'assets/cards/fel-flame-executor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (95, 'soulbound-warden', '缚魂狱卒', '发动（2），你的恶魔各吞食酒馆中的一个随从，获得其属性值', 3, 5, 4, 'assets/cards/soulbound-warden.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (96, 'ghostly-illusionist', '鬼影幻术师', '亡语，获取一张理性癫狂', 4, 2, 4, 'assets/cards/ghostly-illusionist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (97, 'sacrificed-wrathguard', '牺牲的愤怒卫士', '亡语，使酒馆中的随从在本局对战中获取 +2/+1。发动（1），提升此效果', 6, 3, 4, 'assets/cards/sacrificed-wrathguard.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (98, 'gunpowder-transporter', '火药运输工', '每当你花掉 5 枚铸币，使你的海盗获得 +3/+1。（还剩 5 枚！）', 2, 5, 4, 'assets/cards/gunpowder-transporter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (99, 'sad-balladeer', '苦情民谣歌手', '战吼，使一个海盗获得 +2 生命值。（在本回合中你每花费一枚铸币都会提升！）', 3, 4, 4, 'assets/cards/sad-balladeer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (100, 'blade-collector', '刀剑收藏家', '同时对其攻击目标相邻的敌人造成伤害', 3, 2, 4, 'assets/cards/blade-collector.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (101, 'top-thief', '顶尖大盗', '进击，随机获取一张悬赏令', 4, 6, 4, 'assets/cards/top-thief.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (102, 'high-seas-extortionist', '海上勒索师', '在本局对战中，你每使用一张金色随从牌，便拥有 +7/+7（无论本随从在哪）', 7, 7, 4, 'assets/cards/high-seas-extortionist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (103, 'transit-constructor', '转运构筑机', '亡语，随机获取一张磁力扩音机', 5, 2, 4, 'assets/cards/transit-constructor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (104, 'enchanted-sentinel', '附魔哨卫', '磁力。你的酒馆法术使随从额外获得 +1/+1', 3, 5, 4, 'assets/cards/enchanted-sentinel.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (105, 'replay-drone', '复映无人机', '圣盾。发动（1），在本回合中，对本随从的下一个磁力吸附额外触发一次', 5, 2, 4, 'assets/cards/replay-drone.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (106, 'colorful-robot', '炫彩机器人', '每当你对机械施放法术，对其磁力吸附一个 5/5 的卫星', 5, 5, 4, 'assets/cards/colorful-robot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (107, 'obsessive-poet-dragon', '执念诗心龙', '圣盾。相邻的龙可永久保留战斗阶段获得的额外关键词和属性值', 2, 3, 4, 'assets/cards/obsessive-poet-dragon.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (108, 'bronze-timewalker', '青铜时光行者', '进击，随机获取一张多彩幼龙', 4, 5, 4, 'assets/cards/bronze-timewalker.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (109, 'natal-escape-drake', '天诞逃生飞龙', '发动（1），触发一个友方随从的进击效果', 4, 7, 4, 'assets/cards/natal-escape-drake.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (110, 'runic-arcanist', '符文奥术师', '战斗开始时，施放闪亮的戒指，触发两次', 2, 4, 4, 'assets/cards/runic-arcanist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (111, 'banana-ape', '香蕉猛猿', '在战斗中，在你召唤一只野兽后，使其攻击力翻倍', 3, 6, 4, 'assets/cards/banana-ape.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (112, 'nimble-serpent', '狡捷灵蛇', '亡语，你的队友随机获取一张亡语随从牌', 6, 1, 4, 'assets/cards/nimble-serpent.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (113, 'headhunter-gryphon', '猎头狮鹫', '进击，随机获取一张野兽牌', 3, 5, 4, 'assets/cards/headhunter-gryphon.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (114, 'sharp-shark', '尖利的鲨鱼', '当你出售本随从时，刷新酒馆且其中有一个鱼饵，并使你最左边的野兽攻击该鱼饵', 4, 5, 4, 'assets/cards/sharp-shark.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (115, 'hoarding-hyena', '囤食土狼', '进击，召唤一只美味龙虾', 4, 6, 4, 'assets/cards/hoarding-hyena.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (116, 'cage-gnawer', '啮笼鼠', '每当一只友方野兽攻击，使你的野兽获得 +2/+1', 2, 7, 4, 'assets/cards/cage-gnawer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (117, 'club-quilboar', '狂棍野猪人', '风怒。进击，本随从对你的所有其他随从各使用一张鲜血宝石', 2, 7, 4, 'assets/cards/club-quilboar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (118, 'geomancer-rugug', '地卜大师鲁古格', '圣盾。每当一张鲜血宝石被用于本随从时，本随从对一个不同的友方随从使用一张鲜血宝石', 4, 6, 4, 'assets/cards/geomancer-rugug.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (119, 'razorfen-fan-dancer', '剃刀沼泽舞扇者', '战吼，亡语，获取一张鲜血宝石弹幕', 5, 3, 4, 'assets/cards/razorfen-fan-dancer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (120, 'thorn-digger', '棘刺挖掘工', '进击，随机获取一张抉择牌', 3, 6, 4, 'assets/cards/thorn-digger.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (121, 'snare-trapper', '圈套陷阱师', '抉择：随机获取一张野猪人牌；或者使你的铸币上限提高 1 枚', 4, 4, 4, 'assets/cards/snare-trapper.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (122, 'fillet-murloc', '裁脍鱼人', '当本牌在你手牌中时，在你使用一张鱼人牌后，获得 +6/+6', 6, 6, 4, 'assets/cards/fillet-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (123, 'gormling-feaster', '戈姆蛴食客', '嘲讽。战吼，亡语：获取一张海鲜乱炖', 4, 3, 4, 'assets/cards/gormling-feaster.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (124, 'kelp-guardian', '海藻护卫', '发动（1）：触发一个友方随从的战吼', 5, 5, 4, 'assets/cards/kelp-guardian.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (125, 'twilight-tidehunter', '暮光猎潮者', '每当你对本随从施放法术，使你手牌中最左边的随从牌获得 +9/+9', 3, 7, 4, 'assets/cards/twilight-tidehunter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (126, 'mechafin-murloc', '机鳍鱼人', '在你的回合结束时，获取两张消耗为（1）的酒馆法术牌', 6, 5, 4, 'assets/cards/mechafin-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (127, 'refresh-anomaly', '刷新畸体', '战吼：获得 2 次免费的刷新', 4, 5, 4, 'assets/cards/refresh-anomaly.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (129, 'lively-freshwater-elemental', '活泼的淡水元素', '亡语：你和你的队友各获得两次免费的刷新', 6, 4, 4, 'assets/cards/lively-freshwater-elemental.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (130, 'guardian-ekuron', '守护者艾库隆', '圣盾。每当你使用一张元素牌，直到下个回合，使其获得圣盾', 3, 1, 4, 'assets/cards/guardian-ekuron.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (131, 'blazing-genie', '爆焰灯神', '战吼：在本局对战中，在酒馆刷新后，使酒馆中一个随机随从获得 +10/+10', 5, 5, 4, 'assets/cards/blazing-genie.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (132, 'mana-wisp', '魔网浮灵', '战吼，亡语：获取一张奥术吸收', 4, 6, 4, 'assets/cards/mana-wisp.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (133, 'living-prison', '活体监牢', '发动（1）：获得你在本回合中购买的下一个随从的属性值', 4, 5, 4, 'assets/cards/living-prison.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (134, 'air-pitcher', '空气投球手', '当你出售本随从时，使你的随从获得 +2/+2。提升你此后投球手的效果', 6, 6, 4, 'assets/cards/air-pitcher.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (135, 'eternal-summoner', '永恒召唤者', '复生。亡语，召唤 1 个永恒骑士', 8, 1, 5, 'assets/cards/eternal-summoner.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (136, 'drust-butcher', '德鲁斯特堕落屠夫', '复仇（4），获取一张宰割', 2, 7, 5, 'assets/cards/drust-butcher.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (137, 'eternal-tycoon', '永恒大亨', '复仇（5），召唤一个永恒骑士并使其立即发起攻击', 4, 8, 5, 'assets/cards/eternal-tycoon.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (138, 'shrouded-banshee', '障蔽女妖', '在一个友方随从复生后，获得圣盾和 +8/+8', 8, 8, 5, 'assets/cards/shrouded-banshee.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (139, 'little-lich-hoarder', '小巫妖囤积者', '复仇（3），获取本场战斗中在你初始战队中的一个随从的一张原始版复制', 6, 9, 5, 'assets/cards/little-lich-hoarder.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (140, 'gluttonous-urzul', '贪食的乌祖尔', '嘲讽。在你使用一张恶魔牌后，随机吞食酒馆中的一个随从，获得其属性值', 4, 6, 5, 'assets/cards/gluttonous-urzul.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (141, 'ticondrius', '提克迪奥斯', '在你的英雄受到伤害后，使你的恶魔获得 +4/+4', 4, 4, 5, 'assets/cards/ticondrius.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (142, 'fallen-messenger', '堕落者信使', '战吼，在本局对战中，你的队伍酒馆中的随从拥有 +3/+2', 9, 6, 5, 'assets/cards/fallen-messenger.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (143, 'demon-interferer', '恶魔干扰者', '每当你对本随从施放法术，使酒馆中的随从在本局对战中获得 +1/+2', 4, 7, 5, 'assets/cards/demon-interferer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (144, 'nimble-escapee', '灵巧的逃亡者', '发动（1），使酒馆中的所有随从获得 +8/+8，嘲讽，圣盾或风怒', 8, 8, 5, 'assets/cards/nimble-escapee.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (145, 'elite-navigator', '精英导航员', '战吼，使一个等级 4 或以下的友方海盗变为金色', 5, 5, 5, 'assets/cards/elite-navigator.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (146, 'shipwrecked-buccaneer', '船难海贼', '战吼，亡语，随机获取一张悬赏令', 5, 4, 5, 'assets/cards/shipwrecked-buccaneer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (147, 'proud-privateer', '骄傲的私掠者', '你的悬赏令会施放两次', 8, 8, 5, 'assets/cards/proud-privateer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (148, 'captain-eudora', '舰长尤朵拉', '亡语，使你的随从获得 +8/+8，金色随从可永久保留此效果', 10, 3, 5, 'assets/cards/captain-eudora.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (149, 'ambitious-deserter', '上进的逃兵', '在你花掉 5 枚铸币后，获取一张上锁宝箱。如果你已有宝箱，改为使其提前 1 回合打开。（还剩 5 枚！）', 7, 5, 5, 'assets/cards/ambitious-deserter.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (150, 'reinforcement-system', '增援系统', '在你的回合结束时，使你的队友战队中的一个随从获得圣盾', 4, 5, 5, 'assets/cards/reinforcement-system.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (151, 'charged-empress', '蓄能女沙皇', '圣盾。每当你施放一个酒馆法术时，使你具有圣盾的随从获得 +4 攻击力', 4, 1, 5, 'assets/cards/charged-empress.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (152, 'spark-destroyer', '火花破坏机', '每当你使用一张机械牌，对其磁力吸附一个 2/2 的卫星并提升此效果', 8, 8, 5, 'assets/cards/spark-destroyer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (153, 'clever-robot', '机智的机器人', '在你的回合结束时，随机为本随从磁力吸附一个扩音机，并获取一张该扩音机的复制', 4, 8, 5, 'assets/cards/clever-robot.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (154, 'arcane-guardian-kalecgos', '奥术守护者卡雷苟斯', '在你触发一个战吼后，使你的龙获得 +2/+2', 4, 12, 5, 'assets/cards/arcane-guardian-kalecgos.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (155, 'selfless-sightseer', '无私的观光客', '战吼，你的队伍的铸币上限提高（1）枚', 6, 2, 5, 'assets/cards/selfless-sightseer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (156, 'firescale-hoarder', '火鳞囤积者', '战吼，亡语，获取一张闪亮的戒指', 5, 5, 5, 'assets/cards/firescale-hoarder.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (157, 'felfire-spellwyrm', '邪火咒龙', '在你的回合结束时，你的酒馆法术在本局对战中使随从额外获得 +1/+1', 6, 5, 5, 'assets/cards/felfire-spellwyrm.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (158, 'dragonkin-caretaker', '龙族看护员', '战吼，亡语，随机获取一张多彩幼龙', 7, 4, 5, 'assets/cards/dragonkin-caretaker.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (159, 'messenger-of-hope', '希望信使', '战斗开始时，使你的随从获得 +4/+3。（在一个友方随从失去圣盾后永久提升！）', 4, 3, 5, 'assets/cards/messenger-of-hope.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (160, 'eerie-constrictor', '阴森巨蟒', '亡语，随机召唤 2 个亡语随从', 7, 7, 5, 'assets/cards/eerie-constrictor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (161, 'goldrinn', '巨狼戈德林', '亡语，直到下个回合，你的野兽拥有 +7/+7', 7, 7, 5, 'assets/cards/goldrinn.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (162, 'turquoise-skitterer', '绿松石飞掠虫', '亡语，在本局对战中，你的甲虫拥有 +5/+5。召唤一只 2/2 的甲虫', 5, 5, 5, 'assets/cards/turquoise-skitterer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (163, 'deepsea-behemoth', '深潜巨兽', '每当你召唤野兽时，使其获得 +3 攻击力并永久提升此效果', 3, 9, 5, 'assets/cards/deepsea-behemoth.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (164, 'sewer-rat-boss', '下水道老鼠头目', '亡语，召唤两只下水道老鼠。下水道老鼠能召唤 2/3 并具有嘲讽的乌龟', 4, 6, 5, 'assets/cards/sewer-rat-boss.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (165, 'fel-quilboar', '邪能野猪人', '在你施放 3 个法术后，吞食酒馆中的一个随从，获得其属性值。（还剩 3 个！）', 2, 6, 5, 'assets/cards/fel-quilboar.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (166, 'balloon-surveyor', '热气球测绘员', '从你手牌中使用的鲜血宝石会额外施放一次', 3, 7, 5, 'assets/cards/balloon-surveyor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (167, 'razorfen-vineweaver', '剃刀沼泽织藤者', '进击，本随从对自身使用 4 张永久的鲜血宝石', 4, 4, 5, 'assets/cards/razorfen-vineweaver.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (168, 'blood-researcher', '鲜血精研者', '进击，在本局对战中，你的鲜血宝石使随从额外获得 +1/+1', 4, 9, 5, 'assets/cards/blood-researcher.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (169, 'primalfin-scout', '蛮鱼斥候', '战吼：如果你控制着其他鱼人，发现一张鱼人牌', 3, 2, 5, 'assets/cards/primalfin-scout.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (170, 'hacker-murloc', '黑客鱼人', '战吼：使你的其他随从获得 +3/+2。（你的战队中每有一个不同的额外关键词都会提升！）', 5, 3, 5, 'assets/cards/hacker-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (171, 'bold-poison-murloc', '怒胆喷毒鱼人', '烈毒。进击：使另一个友方鱼人获得烈毒', 1, 10, 5, 'assets/cards/bold-poison-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (172, 'fanatical-costume-murloc', '狂热变装鱼人', '圣盾。战斗开始时：获得你手牌中攻击力最高的随从牌的攻击力', 4, 5, 5, 'assets/cards/fanatical-costume-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (173, 'sewer-escape-murloc', '下水道逃生鱼人', '发动（1）：使另一个鱼人获得 +7/+7 和一个随机额外关键词', 7, 7, 5, 'assets/cards/sewer-escape-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (174, 'tidecaller-shaman', '萨满招潮者', '每当你对一个鱼人施放法术，使你手牌中和场上的鱼人获得 +3/+4', 6, 9, 5, 'assets/cards/tidecaller-shaman.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (175, 'living-azerite', '活化艾泽里特', '每当你施放一个酒馆法术，使酒馆中的元素在本局对战中获 得 +3/+3', 6, 6, 5, 'assets/cards/living-azerite.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (176, 'air-wraith', '空气亡魂', '在你花掉 7 枚铸币后，施放乘借东风。（还剩 7 枚！）', 3, 6, 5, 'assets/cards/air-wraith.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (177, 'firelands-ember', '火焰之地的逸火', '战吼：获取一张燃焰', 5, 7, 5, 'assets/cards/firelands-ember.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (178, 'lethal-striker', '致命打击者', '复仇（4），随机获取一张亡灵牌。亡语，从你的手牌中召唤它，其登场仅限本场战斗', 8, 8, 6, 'assets/cards/lethal-striker.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (179, 'forsaken-weaver', '被遗忘者纺织工', '在你施放一个酒馆法术后，你的亡灵在本局对战中拥有 +3 攻击力（无论它们在哪）', 3, 8, 6, 'assets/cards/forsaken-weaver.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (180, 'fashion-phantom', '时尚魅影', '在一个友方随从复生后，使你最右边的亡灵获得等同于复生的随从攻击力的属性值', 6, 8, 6, 'assets/cards/fashion-phantom.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (181, 'dark-glowmaw', '黑暗炫魔', '在你的队友出售一个随从后，获得该随从的属性值。（每回合一次。）', 4, 7, 6, 'assets/cards/dark-glowmaw.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (182, 'warped-wrathguard', '扭曲的愤怒卫士', '在你出售一个随从后，在你的下一次刷新中添加一个恶魔饲料', 8, 8, 6, 'assets/cards/warped-wrathguard.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (183, 'eredar-escape-artist', '艾瑞达逃脱大师', '在你的英雄受到 5 点伤害后，获取一张腐化糕点。（还剩 5 点！）', 5, 10, 6, 'assets/cards/eredar-escape-artist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (184, 'admiral-rogers', '空军上将罗杰斯', '在你花掉 9 枚铸币后，随机获取一张悬赏令。（还剩 9 枚！）', 4, 5, 6, 'assets/cards/admiral-rogers.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (185, 'quiet-deliveryman', '安静的投递员', '战吼，随机获取一张等级 4 的金色随从牌，该金色随从牌不会获得三连奖励', 7, 7, 6, 'assets/cards/quiet-deliveryman.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (186, 'plunder-master-hooka', '掠夺大师钩牙', '在你发现一张牌后，使你的海盗获得 +1/+1。（在本局对战中你每使用过一张金色随从牌都会提升！）', 5, 5, 6, 'assets/cards/plunder-master-hooka.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (187, 'versatile-support-drone', '多面辅助无人机', '在你的回合结束时，你的随从每拥有一个磁力效果，使其获得 +4/+5', 4, 5, 6, 'assets/cards/versatile-support-drone.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (188, 'transit-reactor', '转运反应堆', '磁力。在本局对战中，你的队伍每传递过一次，便拥有 +3/+3（无论本随从在哪）', 3, 3, 6, 'assets/cards/transit-reactor.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (189, 'fallen-flying-machine', '坠落的飞天魔像', '圣盾。在本局对战中，你每触发过一次亡语，便拥有 +4/+2（无论本随从在哪）', 4, 2, 6, 'assets/cards/fallen-flying-machine.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (190, 'auto-reveille', '自动起床号', '在你购买 3 张牌后，随机为本随从磁力吸附一个扩音机，并获取一张该扩音机的复制。（还剩 3 张！）', 4, 8, 6, 'assets/cards/auto-reveille.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (191, 'crimson-defender-drake', '赤红守备巨龙', '圣盾。风怒。进击，施放威猛龙息', 9, 7, 6, 'assets/cards/crimson-defender-drake.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (192, 'valiant-broodmother', '英勇的巢母', '进击，获得圣盾。战斗开始时，立即发起攻击', 7, 7, 6, 'assets/cards/valiant-broodmother.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (193, 'doom-chaser-bird', '逐亡陆行鸟', '在一个友方进击随从攻击后，触发你最左边的亡语', 10, 11, 6, 'assets/cards/doom-chaser-bird.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (194, 'tyrant-scorpion', '暴虐巨蝎', '在一个友方随从攻击后，在本局对战中，你的甲虫拥有 +4/+4。亡语，召唤一只 2/2 的甲虫', 6, 7, 6, 'assets/cards/tyrant-scorpion.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (195, 'blood-champion', '鲜血勇士', '战吼，亡语，在本局对战中，你的鲜血宝石使随从额外获得 +2/+1', 9, 4, 6, 'assets/cards/blood-champion.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (196, 'speed-quilboar-knight', '极速野猪骑士', '在你使用一张抉择牌后，本随从对你的所有野猪人各使用 2 张鲜血宝石', 6, 8, 6, 'assets/cards/speed-quilboar-knight.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (197, 'loyal-accomplice', '忠实的帮凶', '在你的回合结束时，本随从对你的队友的所有随从各使用一张鲜血宝石', 6, 5, 6, 'assets/cards/loyal-accomplice.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (198, 'veteran-outlaw', '老牌恶匪', '抉择：本随从对你的所有随从各使用 3 张鲜血宝石；或者施放 3 次鲜血宝石弹幕', 8, 8, 6, 'assets/cards/veteran-outlaw.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (199, 'victorious-geomancer', '得胜的地卜术师', '发动（2），获取 6 张鲜血宝石。对你最左边的随从施放手牌中放不下的宝石', 10, 10, 6, 'assets/cards/victorious-geomancer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (200, 'little-blindeye', '小瞎眼', '在你的回合结束时，触发相邻随从的战吼', 8, 5, 6, 'assets/cards/little-blindeye.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (201, 'chorus-murloc', '合唱鱼人', '战斗开始时：获得你手牌中所有随从牌的属性值', 6, 6, 6, 'assets/cards/chorus-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (202, 'fel-fin-mycologist', '魔鳍真菌学家', '每回合一次。在你购买一个酒馆法术后，获取一张 1/1 的鱼人并教会它该法术。（还剩 1 次！）', 4, 8, 6, 'assets/cards/fel-fin-mycologist.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (203, 'surprise-elemental', '惊喜元素', '圣盾。可以与任意元素三连', 8, 8, 6, 'assets/cards/surprise-elemental.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (204, 'ultraviolet-ascendant', '极紫外升腾者', '战斗开始时：使你的其他元素获得 +4/+4。（在你使用一张元素牌后提升！）', 8, 8, 6, 'assets/cards/ultraviolet-ascendant.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (205, 'unbound-thunderstorm', '无羁雷暴', '在你使用 3 张元素牌后，获得酒馆中生命值最高的随从的属性值。（还剩 3 张！）', 3, 9, 6, 'assets/cards/unbound-thunderstorm.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (206, 'stitch-recycler', '缝合回收者', '战斗开始时，消灭本随从左边的随从。亡语，召唤被消灭随从的完全相同的复制（缝合回收者除外）', 16, 4, 7, 'assets/cards/stitch-recycler.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (207, 'sargeras-champion', '萨格拉斯的勇士', '战吼，亡语，使酒馆中的随从在本局对战中获得 +12/+12', 12, 12, 7, 'assets/cards/sargeras-champion.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (208, 'captain-shandel', '杉德尔船长', '战吼，使一个等级 6 或以下的友方随从变为金色', 9, 9, 7, 'assets/cards/captain-shandel.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (209, 'polarity-b-boxer', '极性B-Box拳手', '每当你对一个不同的随从磁力吸附时，还会对本随从磁力吸附', 5, 10, 7, 'assets/cards/polarity-b-boxer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (210, 'obsidian-plunderer', '黑曜石掠夺者', '进击，对目标及一个相邻的随从造成等同于本随从攻击力的伤害', 11, 11, 7, 'assets/cards/obsidian-plunderer.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (211, 'sturdy-kodo', '坚韧的科多兽', '在战斗中，在你召唤一个不同的随从后，使其获得本随从的双倍最大属性值。（每场战斗限 3 次。）', 15, 30, 7, 'assets/cards/sturdy-kodo.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (212, 'dungeon-bully', '囚牢恶霸', '进击，召唤一个具有本随从属性值的魔像，并使其率先攻击目标', 13, 17, 7, 'assets/cards/dungeon-bully.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (213, 'future-murloc', '未来鱼人', '在你的回合结束时，使你手牌中最左边的随从牌获得本随从的属性值', 17, 23, 7, 'assets/cards/future-murloc.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (214, 'stone-age-elemental', '石器时代顽石', '在你购买一个随从后，使其获得 +20/+20 并使其属性值翻倍。（每回合一次。）', 10, 10, 7, 'assets/cards/stone-age-elemental.png', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.cards VALUES (8, 'unplugger', '拔线机', '圣盾。亡语，召唤一个 1/1 的微型机器人', 1, 1, 1, 'assets/cards/unplugger.png', '2026-11-13 16:16:50.137526+03');


--
-- Data for Name: tribes; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.tribes VALUES (1, '亡灵', '亡语、复生与召唤', '#6f7a86');
INSERT INTO public.tribes VALUES (2, '恶魔', '吞噬、成长与高风险收益', '#8f3b3b');
INSERT INTO public.tribes VALUES (3, '海盗', '铸币、攻击与战斗节奏', '#b06a2c');
INSERT INTO public.tribes VALUES (4, '机械', '磁力、圣盾与机械协同', '#9a7a3d');
INSERT INTO public.tribes VALUES (5, '龙', '战斗开始、成长与高费核心', '#3f7c8f');
INSERT INTO public.tribes VALUES (6, '野兽', '召唤、进化与场面扩张', '#6d7f3f');
INSERT INTO public.tribes VALUES (7, '野猪人', '鲜血宝石与属性成长', '#a34d5f');
INSERT INTO public.tribes VALUES (8, '鱼人', '战吼、手牌成长与鱼人协同', '#3f8f7a');
INSERT INTO public.tribes VALUES (9, '元素', '酒馆刷新、法术与元素成长', '#8b5fa8');
INSERT INTO public.tribes VALUES (10, '纳迦', '法术、塑造与法术协同', '#5f6fa8');


--
-- Data for Name: cards_tribes; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.cards_tribes VALUES (206, 1, true);
INSERT INTO public.cards_tribes VALUES (180, 1, true);
INSERT INTO public.cards_tribes VALUES (179, 1, true);
INSERT INTO public.cards_tribes VALUES (178, 1, true);
INSERT INTO public.cards_tribes VALUES (139, 1, true);
INSERT INTO public.cards_tribes VALUES (138, 1, true);
INSERT INTO public.cards_tribes VALUES (137, 1, true);
INSERT INTO public.cards_tribes VALUES (136, 1, true);
INSERT INTO public.cards_tribes VALUES (135, 1, true);
INSERT INTO public.cards_tribes VALUES (91, 1, true);
INSERT INTO public.cards_tribes VALUES (90, 1, true);
INSERT INTO public.cards_tribes VALUES (89, 1, true);
INSERT INTO public.cards_tribes VALUES (88, 1, true);
INSERT INTO public.cards_tribes VALUES (64, 1, true);
INSERT INTO public.cards_tribes VALUES (51, 1, true);
INSERT INTO public.cards_tribes VALUES (50, 1, true);
INSERT INTO public.cards_tribes VALUES (49, 1, true);
INSERT INTO public.cards_tribes VALUES (21, 1, true);
INSERT INTO public.cards_tribes VALUES (20, 1, true);
INSERT INTO public.cards_tribes VALUES (19, 1, true);
INSERT INTO public.cards_tribes VALUES (3, 1, true);
INSERT INTO public.cards_tribes VALUES (2, 1, true);
INSERT INTO public.cards_tribes VALUES (1, 1, true);
INSERT INTO public.cards_tribes VALUES (207, 2, true);
INSERT INTO public.cards_tribes VALUES (183, 2, true);
INSERT INTO public.cards_tribes VALUES (182, 2, true);
INSERT INTO public.cards_tribes VALUES (181, 2, true);
INSERT INTO public.cards_tribes VALUES (165, 2, true);
INSERT INTO public.cards_tribes VALUES (157, 2, true);
INSERT INTO public.cards_tribes VALUES (144, 2, true);
INSERT INTO public.cards_tribes VALUES (143, 2, true);
INSERT INTO public.cards_tribes VALUES (142, 2, true);
INSERT INTO public.cards_tribes VALUES (141, 2, true);
INSERT INTO public.cards_tribes VALUES (140, 2, true);
INSERT INTO public.cards_tribes VALUES (97, 2, true);
INSERT INTO public.cards_tribes VALUES (96, 2, true);
INSERT INTO public.cards_tribes VALUES (95, 2, true);
INSERT INTO public.cards_tribes VALUES (94, 2, false);
INSERT INTO public.cards_tribes VALUES (93, 2, true);
INSERT INTO public.cards_tribes VALUES (92, 2, true);
INSERT INTO public.cards_tribes VALUES (54, 2, true);
INSERT INTO public.cards_tribes VALUES (53, 2, true);
INSERT INTO public.cards_tribes VALUES (52, 2, true);
INSERT INTO public.cards_tribes VALUES (24, 2, true);
INSERT INTO public.cards_tribes VALUES (23, 2, true);
INSERT INTO public.cards_tribes VALUES (22, 2, true);
INSERT INTO public.cards_tribes VALUES (4, 2, true);
INSERT INTO public.cards_tribes VALUES (208, 3, true);
INSERT INTO public.cards_tribes VALUES (186, 3, true);
INSERT INTO public.cards_tribes VALUES (185, 3, true);
INSERT INTO public.cards_tribes VALUES (184, 3, true);
INSERT INTO public.cards_tribes VALUES (149, 3, true);
INSERT INTO public.cards_tribes VALUES (148, 3, true);
INSERT INTO public.cards_tribes VALUES (147, 3, true);
INSERT INTO public.cards_tribes VALUES (146, 3, true);
INSERT INTO public.cards_tribes VALUES (145, 3, true);
INSERT INTO public.cards_tribes VALUES (102, 3, true);
INSERT INTO public.cards_tribes VALUES (101, 3, true);
INSERT INTO public.cards_tribes VALUES (100, 3, true);
INSERT INTO public.cards_tribes VALUES (99, 3, true);
INSERT INTO public.cards_tribes VALUES (98, 3, true);
INSERT INTO public.cards_tribes VALUES (61, 3, true);
INSERT INTO public.cards_tribes VALUES (60, 3, false);
INSERT INTO public.cards_tribes VALUES (59, 3, true);
INSERT INTO public.cards_tribes VALUES (58, 3, true);
INSERT INTO public.cards_tribes VALUES (57, 3, true);
INSERT INTO public.cards_tribes VALUES (56, 3, true);
INSERT INTO public.cards_tribes VALUES (55, 3, false);
INSERT INTO public.cards_tribes VALUES (27, 3, true);
INSERT INTO public.cards_tribes VALUES (26, 3, true);
INSERT INTO public.cards_tribes VALUES (25, 3, true);
INSERT INTO public.cards_tribes VALUES (6, 3, true);
INSERT INTO public.cards_tribes VALUES (5, 3, true);
INSERT INTO public.cards_tribes VALUES (209, 4, true);
INSERT INTO public.cards_tribes VALUES (190, 4, true);
INSERT INTO public.cards_tribes VALUES (189, 4, true);
INSERT INTO public.cards_tribes VALUES (188, 4, true);
INSERT INTO public.cards_tribes VALUES (187, 4, true);
INSERT INTO public.cards_tribes VALUES (153, 4, true);
INSERT INTO public.cards_tribes VALUES (152, 4, true);
INSERT INTO public.cards_tribes VALUES (151, 4, true);
INSERT INTO public.cards_tribes VALUES (150, 4, true);
INSERT INTO public.cards_tribes VALUES (126, 4, true);
INSERT INTO public.cards_tribes VALUES (106, 4, true);
INSERT INTO public.cards_tribes VALUES (105, 4, true);
INSERT INTO public.cards_tribes VALUES (104, 4, true);
INSERT INTO public.cards_tribes VALUES (103, 4, true);
INSERT INTO public.cards_tribes VALUES (67, 4, true);
INSERT INTO public.cards_tribes VALUES (66, 4, true);
INSERT INTO public.cards_tribes VALUES (65, 4, true);
INSERT INTO public.cards_tribes VALUES (64, 4, false);
INSERT INTO public.cards_tribes VALUES (63, 4, true);
INSERT INTO public.cards_tribes VALUES (62, 4, true);
INSERT INTO public.cards_tribes VALUES (31, 4, true);
INSERT INTO public.cards_tribes VALUES (30, 4, true);
INSERT INTO public.cards_tribes VALUES (29, 4, true);
INSERT INTO public.cards_tribes VALUES (28, 4, true);
INSERT INTO public.cards_tribes VALUES (7, 4, true);
INSERT INTO public.cards_tribes VALUES (210, 5, true);
INSERT INTO public.cards_tribes VALUES (192, 5, true);
INSERT INTO public.cards_tribes VALUES (191, 5, true);
INSERT INTO public.cards_tribes VALUES (159, 5, true);
INSERT INTO public.cards_tribes VALUES (158, 5, true);
INSERT INTO public.cards_tribes VALUES (157, 5, false);
INSERT INTO public.cards_tribes VALUES (156, 5, false);
INSERT INTO public.cards_tribes VALUES (155, 5, true);
INSERT INTO public.cards_tribes VALUES (154, 5, true);
INSERT INTO public.cards_tribes VALUES (110, 5, true);
INSERT INTO public.cards_tribes VALUES (109, 5, true);
INSERT INTO public.cards_tribes VALUES (108, 5, true);
INSERT INTO public.cards_tribes VALUES (107, 5, true);
INSERT INTO public.cards_tribes VALUES (72, 5, true);
INSERT INTO public.cards_tribes VALUES (71, 5, true);
INSERT INTO public.cards_tribes VALUES (70, 5, true);
INSERT INTO public.cards_tribes VALUES (69, 5, true);
INSERT INTO public.cards_tribes VALUES (68, 5, true);
INSERT INTO public.cards_tribes VALUES (55, 5, true);
INSERT INTO public.cards_tribes VALUES (34, 5, true);
INSERT INTO public.cards_tribes VALUES (33, 5, true);
INSERT INTO public.cards_tribes VALUES (32, 5, true);
INSERT INTO public.cards_tribes VALUES (10, 5, true);
INSERT INTO public.cards_tribes VALUES (9, 5, true);
INSERT INTO public.cards_tribes VALUES (211, 6, true);
INSERT INTO public.cards_tribes VALUES (194, 6, true);
INSERT INTO public.cards_tribes VALUES (193, 6, true);
INSERT INTO public.cards_tribes VALUES (164, 6, true);
INSERT INTO public.cards_tribes VALUES (163, 6, true);
INSERT INTO public.cards_tribes VALUES (162, 6, true);
INSERT INTO public.cards_tribes VALUES (161, 6, true);
INSERT INTO public.cards_tribes VALUES (160, 6, true);
INSERT INTO public.cards_tribes VALUES (116, 6, true);
INSERT INTO public.cards_tribes VALUES (115, 6, true);
INSERT INTO public.cards_tribes VALUES (114, 6, true);
INSERT INTO public.cards_tribes VALUES (113, 6, true);
INSERT INTO public.cards_tribes VALUES (112, 6, true);
INSERT INTO public.cards_tribes VALUES (111, 6, true);
INSERT INTO public.cards_tribes VALUES (75, 6, true);
INSERT INTO public.cards_tribes VALUES (74, 6, true);
INSERT INTO public.cards_tribes VALUES (73, 6, true);
INSERT INTO public.cards_tribes VALUES (60, 6, true);
INSERT INTO public.cards_tribes VALUES (37, 6, true);
INSERT INTO public.cards_tribes VALUES (36, 6, true);
INSERT INTO public.cards_tribes VALUES (35, 6, true);
INSERT INTO public.cards_tribes VALUES (12, 6, true);
INSERT INTO public.cards_tribes VALUES (11, 6, true);
INSERT INTO public.cards_tribes VALUES (212, 7, true);
INSERT INTO public.cards_tribes VALUES (199, 7, true);
INSERT INTO public.cards_tribes VALUES (198, 7, true);
INSERT INTO public.cards_tribes VALUES (197, 7, true);
INSERT INTO public.cards_tribes VALUES (196, 7, true);
INSERT INTO public.cards_tribes VALUES (195, 7, true);
INSERT INTO public.cards_tribes VALUES (168, 7, true);
INSERT INTO public.cards_tribes VALUES (167, 7, true);
INSERT INTO public.cards_tribes VALUES (166, 7, true);
INSERT INTO public.cards_tribes VALUES (165, 7, false);
INSERT INTO public.cards_tribes VALUES (121, 7, true);
INSERT INTO public.cards_tribes VALUES (120, 7, true);
INSERT INTO public.cards_tribes VALUES (119, 7, true);
INSERT INTO public.cards_tribes VALUES (118, 7, true);
INSERT INTO public.cards_tribes VALUES (117, 7, true);
INSERT INTO public.cards_tribes VALUES (81, 7, true);
INSERT INTO public.cards_tribes VALUES (80, 7, true);
INSERT INTO public.cards_tribes VALUES (79, 7, true);
INSERT INTO public.cards_tribes VALUES (78, 7, true);
INSERT INTO public.cards_tribes VALUES (77, 7, true);
INSERT INTO public.cards_tribes VALUES (76, 7, true);
INSERT INTO public.cards_tribes VALUES (41, 7, true);
INSERT INTO public.cards_tribes VALUES (40, 7, true);
INSERT INTO public.cards_tribes VALUES (39, 7, true);
INSERT INTO public.cards_tribes VALUES (38, 7, true);
INSERT INTO public.cards_tribes VALUES (14, 7, true);
INSERT INTO public.cards_tribes VALUES (13, 7, true);
INSERT INTO public.cards_tribes VALUES (213, 8, true);
INSERT INTO public.cards_tribes VALUES (202, 8, true);
INSERT INTO public.cards_tribes VALUES (201, 8, true);
INSERT INTO public.cards_tribes VALUES (200, 8, true);
INSERT INTO public.cards_tribes VALUES (174, 8, true);
INSERT INTO public.cards_tribes VALUES (173, 8, true);
INSERT INTO public.cards_tribes VALUES (172, 8, true);
INSERT INTO public.cards_tribes VALUES (171, 8, true);
INSERT INTO public.cards_tribes VALUES (170, 8, true);
INSERT INTO public.cards_tribes VALUES (169, 8, true);
INSERT INTO public.cards_tribes VALUES (126, 8, false);
INSERT INTO public.cards_tribes VALUES (125, 8, true);
INSERT INTO public.cards_tribes VALUES (124, 8, true);
INSERT INTO public.cards_tribes VALUES (123, 8, true);
INSERT INTO public.cards_tribes VALUES (122, 8, true);
INSERT INTO public.cards_tribes VALUES (85, 8, true);
INSERT INTO public.cards_tribes VALUES (84, 8, true);
INSERT INTO public.cards_tribes VALUES (83, 8, true);
INSERT INTO public.cards_tribes VALUES (82, 8, true);
INSERT INTO public.cards_tribes VALUES (44, 8, true);
INSERT INTO public.cards_tribes VALUES (43, 8, true);
INSERT INTO public.cards_tribes VALUES (42, 8, true);
INSERT INTO public.cards_tribes VALUES (16, 8, true);
INSERT INTO public.cards_tribes VALUES (15, 8, true);
INSERT INTO public.cards_tribes VALUES (214, 9, true);
INSERT INTO public.cards_tribes VALUES (205, 9, true);
INSERT INTO public.cards_tribes VALUES (204, 9, true);
INSERT INTO public.cards_tribes VALUES (203, 9, true);
INSERT INTO public.cards_tribes VALUES (177, 9, true);
INSERT INTO public.cards_tribes VALUES (176, 9, true);
INSERT INTO public.cards_tribes VALUES (175, 9, true);
INSERT INTO public.cards_tribes VALUES (134, 9, true);
INSERT INTO public.cards_tribes VALUES (133, 9, true);
INSERT INTO public.cards_tribes VALUES (132, 9, true);
INSERT INTO public.cards_tribes VALUES (131, 9, true);
INSERT INTO public.cards_tribes VALUES (130, 9, true);
INSERT INTO public.cards_tribes VALUES (129, 9, true);
INSERT INTO public.cards_tribes VALUES (128, 9, true);
INSERT INTO public.cards_tribes VALUES (127, 9, true);
INSERT INTO public.cards_tribes VALUES (94, 9, true);
INSERT INTO public.cards_tribes VALUES (87, 9, true);
INSERT INTO public.cards_tribes VALUES (86, 9, true);
INSERT INTO public.cards_tribes VALUES (48, 9, true);
INSERT INTO public.cards_tribes VALUES (47, 9, true);
INSERT INTO public.cards_tribes VALUES (46, 9, true);
INSERT INTO public.cards_tribes VALUES (45, 9, true);
INSERT INTO public.cards_tribes VALUES (18, 9, true);
INSERT INTO public.cards_tribes VALUES (17, 9, true);
INSERT INTO public.cards_tribes VALUES (156, 10, true);
INSERT INTO public.cards_tribes VALUES (8, 4, true);


--
-- Data for Name: feedback; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.feedback VALUES (2, '课程演示', 'demo@example.com', '用于验证数据库连接和表单读取。', '2026-11-13 16:16:50.137526+03');
INSERT INTO public.feedback VALUES (4, '测试用户', 'test@example.com', '这个图鉴页面做得不错。', '2026-11-13 22:09:34.679916+03');
INSERT INTO public.feedback VALUES (5, 'Чжао цзиюй', '2169912271@qq.com', 'kkdahgkja', '2026-11-20 17:13:22.874536+03');


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public.users VALUES (1, 'admin', 'admin@bg.local', 'pbkdf2-sha256$120000$0y+K+zUZ684b3PP6uJkGxg==$Tmq9iRE5/HDEDXz9gobot/h89GAHtTTGPZ4WbRTr43I=', 'admin', '2026-11-13 16:16:50.137526+03');


--
-- Name: cards_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.cards_id_seq', 214, true);


--
-- Name: feedback_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.feedback_id_seq', 5, true);


--
-- Name: tribes_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.tribes_id_seq', 10, true);


--
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public.users_id_seq', 1, true);


--
-- PostgreSQL database dump complete
--



