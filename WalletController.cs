using EconomyService.DTOs;
using EconomyService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EconomyService.Controllers
{
    [ApiController]
    [Route("v1/wallets")]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        // ============================================================
        // CREDIT WALLET
        // ============================================================

        [HttpPost("{playerId}/credit")]
        public async Task<IActionResult> Credit(
            string playerId,
            [FromBody] CreditRequest request)
        {
            var result = await _walletService.CreditAsync(
                playerId,
                request);

            return Ok(result);
        }

        // ============================================================
        // GET WALLET
        // ============================================================

        [HttpGet("{playerId}")]
        public async Task<IActionResult> GetWallet(
            string playerId)
        {
            var result = await _walletService.GetWalletAsync(
                playerId);

            return Ok(result);
        }

        // ============================================================
        // PURCHASE
        // ============================================================

        [HttpPost("{playerId}/purchase")]
        public async Task<IActionResult> Purchase(
            string playerId,
            [FromBody] PurchaseRequest request)
        {
            var result = await _walletService.PurchaseAsync(
                playerId,
                request);

            return Ok(result);
        }

        // ============================================================
        // CLAIM REWARD
        // ============================================================

        [HttpPost("{playerId}/claim-reward")]
        public async Task<IActionResult> ClaimReward(
            string playerId,
            [FromBody] ClaimRewardRequest request)
        {
            var result = await _walletService.ClaimRewardAsync(
                playerId,
                request);

            return Ok(result);
        }

        // ============================================================
        // GET TRANSACTIONS
        // ============================================================

        [HttpGet("{playerId}/transactions")]
        public async Task<IActionResult> GetTransactions(
            string playerId)
        {
            var result = await _walletService.GetTransactionsAsync(
                playerId);

            return Ok(result);
        }
    }
}