using EconomyService.Data;
using EconomyService.DTOs;
using EconomyService.Interfaces;
using EconomyService.Models;
using Microsoft.EntityFrameworkCore;

namespace EconomyService.Services
{
    public class WalletService : IWalletService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public WalletService(ApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<ApiResponse<WalletDto>> CreditAsync(string playerId, CreditRequest request)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return ApiResponse<WalletDto>.Fail("PlayerId is required.", 400);

            if (request == null)
                return ApiResponse<WalletDto>.Fail("Request body is required.", 400);

            if (request.Amount <= 0)
                return ApiResponse<WalletDto>.Fail("Credit amount must be greater than zero.", 400);

            var currentUser = await _currentUserService.GetCurrentUserAsync();

            if (currentUser == null)
                return ApiResponse<WalletDto>.Fail("User not found.", 401);

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == currentUser.Id);

            if (wallet == null)
            {
                wallet = new Wallet
                {
                    PlayerId = playerId.Trim(),
                    UserId = currentUser.Id,
                    Balance = 0,
                    Inventory = new List<string>(),
                    ClaimedRewards = new List<string>()
                };

                _context.Wallets.Add(wallet);
            }
            else if (!string.Equals(wallet.PlayerId, playerId.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return ApiResponse<WalletDto>.Fail(
                    "Wallet does not belong to the specified player.", 404);
            }

            wallet.Balance += request.Amount;

            _context.Transactions.Add(new Transaction
            {
                PlayerId = wallet.PlayerId,
                Type = "Credit",
                Amount = request.Amount,
                Description = string.IsNullOrWhiteSpace(request.Reason)
                    ? "Wallet credited"
                    : request.Reason.Trim()
            });

            await _context.SaveChangesAsync();

            return ApiResponse<WalletDto>.Ok(
                MapWallet(wallet),
                "Currency credited successfully.");
        }

        public async Task<ApiResponse<WalletDto>> GetWalletAsync(string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return ApiResponse<WalletDto>.Fail("PlayerId is required.", 400);

            var currentUser = await _currentUserService.GetCurrentUserAsync();

            if (currentUser == null)
                return ApiResponse<WalletDto>.Fail("User not found.", 401);

            var wallet = await _context.Wallets
                .AsNoTracking()
                .FirstOrDefaultAsync(w =>
                    w.PlayerId == playerId.Trim() &&
                    w.UserId == currentUser.Id);

            if (wallet == null)
                return ApiResponse<WalletDto>.Fail("Wallet not found.", 404);

            return ApiResponse<WalletDto>.Ok(
                MapWallet(wallet),
                "Wallet fetched successfully.");
        }

        public async Task<ApiResponse<WalletDto>> PurchaseAsync(
            string playerId,
            PurchaseRequest request)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return ApiResponse<WalletDto>.Fail("PlayerId is required.", 400);

            if (request == null)
                return ApiResponse<WalletDto>.Fail("Request body is required.", 400);

            if (request.Cost <= 0)
                return ApiResponse<WalletDto>.Fail(
                    "Purchase cost must be greater than zero.", 400);

            if (string.IsNullOrWhiteSpace(request.ItemName))
                return ApiResponse<WalletDto>.Fail(
                    "Item name is required.", 400);

            var currentUser = await _currentUserService.GetCurrentUserAsync();

            if (currentUser == null)
                return ApiResponse<WalletDto>.Fail("User not found.", 401);

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w =>
                    w.UserId == currentUser.Id &&
                    w.PlayerId == playerId.Trim());

            if (wallet == null)
                return ApiResponse<WalletDto>.Fail("Wallet not found.", 404);

            if (wallet.Balance < request.Cost)
                return ApiResponse<WalletDto>.Fail(
                    "Insufficient balance.", 400);

            var itemName = request.ItemName.Trim();

            wallet.Balance -= request.Cost;
            wallet.Inventory = wallet.Inventory.Append(itemName).ToList();

            _context.Transactions.Add(new Transaction
            {
                PlayerId = wallet.PlayerId,
                Type = "Purchase",
                Amount = -request.Cost,
                Description = $"Purchased {itemName}"
            });

            await _context.SaveChangesAsync();

            return ApiResponse<WalletDto>.Ok(
                MapWallet(wallet),
                "Purchase successful.");
        }

        public async Task<ApiResponse<WalletDto>> ClaimRewardAsync(
            string playerId,
            ClaimRewardRequest request)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return ApiResponse<WalletDto>.Fail("PlayerId is required.", 400);

            if (request == null)
                return ApiResponse<WalletDto>.Fail(
                    "Request body is required.", 400);

            if (string.IsNullOrWhiteSpace(request.RewardId))
                return ApiResponse<WalletDto>.Fail(
                    "RewardId is required.", 400);

            var currentUser = await _currentUserService.GetCurrentUserAsync();

            if (currentUser == null)
                return ApiResponse<WalletDto>.Fail("User not found.", 401);

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w =>
                    w.UserId == currentUser.Id &&
                    w.PlayerId == playerId.Trim());

            if (wallet == null)
                return ApiResponse<WalletDto>.Fail("Wallet not found.", 404);

            var rewardId = request.RewardId.Trim();

            if (wallet.ClaimedRewards.Contains(rewardId))
                return ApiResponse<WalletDto>.Fail(
                    "Reward already claimed.", 409);

            wallet.ClaimedRewards = wallet.ClaimedRewards
                .Append(rewardId)
                .ToList();

            _context.Transactions.Add(new Transaction
            {
                PlayerId = wallet.PlayerId,
                Type = "Reward",
                Amount = 0,
                Description = $"Claimed reward: {rewardId}"
            });

            await _context.SaveChangesAsync();

            return ApiResponse<WalletDto>.Ok(
                MapWallet(wallet),
                "Reward claimed successfully.");
        }

        public async Task<ApiResponse<List<TransactionDto>>> GetTransactionsAsync(
            string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return ApiResponse<List<TransactionDto>>.Fail(
                    "PlayerId is required.", 400);

            var currentUser = await _currentUserService.GetCurrentUserAsync();

            if (currentUser == null)
                return ApiResponse<List<TransactionDto>>.Fail(
                    "User not found.", 401);

            var wallet = await _context.Wallets
                .AsNoTracking()
                .FirstOrDefaultAsync(w =>
                    w.UserId == currentUser.Id &&
                    w.PlayerId == playerId.Trim());

            if (wallet == null)
                return ApiResponse<List<TransactionDto>>.Fail(
                    "Wallet not found.", 404);

            var transactions = await _context.Transactions
                .AsNoTracking()
                .Where(t => t.PlayerId == wallet.PlayerId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionDto
                {
                    Type = t.Type,
                    Amount = t.Amount,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<List<TransactionDto>>.Ok(
                transactions,
                "Transactions fetched successfully.");
        }

        private static WalletDto MapWallet(Wallet wallet)
        {
            return new WalletDto
            {
                PlayerId = wallet.PlayerId,
                Balance = wallet.Balance,
                Inventory = wallet.Inventory,
                ClaimedRewards = wallet.ClaimedRewards
            };
        }
    }
}