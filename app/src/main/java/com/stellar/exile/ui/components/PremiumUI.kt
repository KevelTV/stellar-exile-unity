package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.interaction.MutableInteractionSource
import androidx.compose.foundation.interaction.collectIsPressedAsState
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.Text
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.draw.scale
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

// Шаг 5: Кнопка с двойным свечением и градиентом
@Composable
fun NeonButton(
    text: String, gradientColors: List<Color>, enabled: Boolean = true,
    pulse: Boolean = false, progress: Float? = null, onClick: () -> Unit
) {
    val interactionSource = remember { MutableInteractionSource() }
    val isPressed by interactionSource.collectIsPressedAsState()
    val scale by animateFloatAsState(if (isPressed) 0.92f else 1f, label = "scale")
    
    val infiniteTransition = rememberInfiniteTransition(label = "pulse")
    val glowAlpha by infiniteTransition.animateFloat(
        initialValue = 0.2f, targetValue = 0.8f,
        animationSpec = infiniteRepeatable(tween(800), RepeatMode.Reverse), label = "glow"
    )
    val finalAlpha = if (pulse && enabled) glowAlpha else 0f

    Box(
        modifier = Modifier
            .fillMaxWidth().height(52.dp).scale(scale)
            .shadow(16.dp, RoundedCornerShape(12.dp), ambientColor = gradientColors.first().copy(alpha = finalAlpha), spotColor = gradientColors.first().copy(alpha = finalAlpha))
            .clip(RoundedCornerShape(12.dp))
            .background(Brush.horizontalGradient(if (enabled) gradientColors else listOf(Color.DarkGray, Color.Gray)))
            .border(1.dp, Color.White.copy(alpha = 0.4f), RoundedCornerShape(12.dp))
            .clickable(interactionSource = interactionSource, indication = null, enabled = enabled, onClick = onClick),
        contentAlignment = Alignment.Center
    ) {
        if (progress != null) {
            Box(modifier = Modifier.fillMaxHeight().fillMaxWidth(progress).background(Color.White.copy(alpha = 0.15f)))
        }
        Text(text, color = Color.White, fontSize = 14.sp, fontWeight = FontWeight.Black, letterSpacing = 1.sp)
    }
}

// Шаг 6: Стеклянная панель с бликом
@Composable
fun GlassPanel(content: @Composable () -> Unit) {
    Box(
        modifier = Modifier.fillMaxWidth()
            .background(Brush.verticalGradient(listOf(Color(0xFF1A2438).copy(alpha = 0.95f), Color(0xFF0F1420).copy(alpha = 0.95f))))
            .border(BorderStroke(1.dp, Color(0xFF00E5FF).copy(alpha = 0.2f)))
            .padding(8.dp)
    ) { content() }
}

// Шаг 7: Ресурсы с эффектом Shimmer и пульсации
@Composable
fun ShimmerResourceChip(icon: String, value: String, color: Color) {
    val transition = rememberInfiniteTransition(label = "shimmer")
    val translateAnim by transition.animateFloat(
        initialValue = 0f, targetValue = 1000f,
        animationSpec = infiniteRepeatable(tween(1500, easing = LinearEasing), RepeatMode.Restart), label = "shimmer_translate"
    )
    val pulse by transition.animateFloat(
        initialValue = 0.9f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(1000), RepeatMode.Reverse), label = "pulse"
    )

    Box(modifier = Modifier.clip(RoundedCornerShape(12.dp)).background(Color(0xFF1E2A3A)).border(1.dp, color.copy(alpha = 0.3f), RoundedCornerShape(12.dp)).padding(horizontal = 8.dp, vertical = 4.dp)) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Text(icon, fontSize = 12.sp * pulse)
            Spacer(Modifier.width(4.dp))
            Text(value, color = color, fontSize = 12.sp, fontWeight = FontWeight.Bold)
        }
        Box(modifier = Modifier.matchParentSize().background(Brush.linearGradient(
            colors = listOf(Color.Transparent, Color.White.copy(alpha = 0.3f), Color.Transparent),
            start = Offset(translateAnim - 200f, 0f),
            end = Offset(translateAnim, 200f)
        )))
    }
}

// Шаг 8: Карточка героя с аватаром и анимацией
@Composable
fun HeroCard(name: String, level: Int, rarity: Int, isInSlot: Boolean, onReset: () -> Unit, onAssign: () -> Unit) {
    val rarityColor = when (rarity) {
        1 -> Color(0xFFB0BEC5); 2 -> Color(0xFF42A5F5); 3 -> Color(0xFFAB47BC); else -> Color(0xFFFFCA28)
    }
    val avatarEmoji = when (rarity) {
        1 -> "👤"; 2 -> "👨‍🚀"; 3 -> "🦸"; else -> "👑"
    }
    val scale by animateFloatAsState(if (isInSlot) 0.98f else 1f, label = "card_scale")

    Card(
        modifier = Modifier.fillMaxWidth().padding(vertical = 4.dp).scale(scale).border(1.dp, rarityColor.copy(alpha = 0.6f), RoundedCornerShape(12.dp)),
        colors = CardDefaults.cardColors(containerColor = Color(0xFF141A24)), shape = RoundedCornerShape(12.dp)
    ) {
        Row(modifier = Modifier.padding(12.dp).fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Box(modifier = Modifier.size(44.dp).clip(CircleShape).background(rarityColor.copy(alpha = 0.15f)).border(2.dp, rarityColor, CircleShape), contentAlignment = Alignment.Center) {
                    Text(avatarEmoji, fontSize = 22.sp)
                }
                Spacer(Modifier.width(12.dp))
                Column {
                    Text(name, color = rarityColor, fontSize = 14.sp, fontWeight = FontWeight.Bold)
                    Text("УР. $level", color = Color.White, fontSize = 11.sp, fontWeight = FontWeight.Bold)
                    Text("Редкость: ${rarity}", color = rarityColor.copy(alpha = 0.7f), fontSize = 9.sp)
                }
            }
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                SmallNeonButton("СБРОС", Color(0xFFE53935), enabled = level > 1, onClick = onReset)
                SmallNeonButton(if (isInSlot) "В СЛОТЕ" else "В СЛОТ", Color(0xFF43A047), enabled = !isInSlot, onClick = onAssign)
            }
        }
    }
}

@Composable
fun SmallNeonButton(text: String, color: Color, enabled: Boolean, onClick: () -> Unit) {
    Box(modifier = Modifier.height(28.dp).clip(RoundedCornerShape(6.dp)).background(if (enabled) color else Color.DarkGray).clickable(enabled = enabled, onClick = onClick).padding(horizontal = 8.dp), contentAlignment = Alignment.Center) {
        Text(text, color = Color.White, fontSize = 9.sp, fontWeight = FontWeight.Bold)
    }
}

// Шаг 9: Вкладка с уведомлением
@Composable
fun NavTab(icon: String, label: String, isSelected: Boolean, hasNotification: Boolean, onClick: () -> Unit) {
    Box(contentAlignment = Alignment.TopEnd) {
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            modifier = Modifier.clip(RoundedCornerShape(8.dp)).clickable { onClick() }.padding(horizontal = 16.dp, vertical = 8.dp)
        ) {
            Text(icon, fontSize = 20.sp)
            Text(label, color = if (isSelected) Color(0xFF00E5FF) else Color.Gray, fontSize = 10.sp, fontWeight = FontWeight.Bold)
        }
        if (hasNotification) { Box(modifier = Modifier.padding(top = 4.dp, end = 12.dp)) { NotificationDot() } }
    }
}

@Composable
fun NotificationDot() {
    val infiniteTransition = rememberInfiniteTransition(label = "dotPulse")
    val scale by infiniteTransition.animateFloat(initialValue = 0.8f, targetValue = 1.2f, animationSpec = infiniteRepeatable(tween(600), RepeatMode.Reverse), label = "dotScale")
    Box(modifier = Modifier.size(10.dp).scale(scale).background(Color.Red, CircleShape).border(1.dp, Color.White, CircleShape))
}
