#!/usr/bin/env bash
# Creates the Seq alert for failed order workflows. Safe to run more than once.
set -euo pipefail

SEQ_URL="${SEQ_URL:-http://localhost:5341}"

until curl -sf "$SEQ_URL/api" >/dev/null; do sleep 1; done

# create_alert <title> <description> <where> <having> <notification level>
create_alert() {
  if curl -sf "$SEQ_URL/api/alerts/?shared=true" | jq -e --arg t "$1" 'any(.[]; .Title == $t)' >/dev/null; then
    echo "Alert '$1' already exists."
    return
  fi

  curl -sf "$SEQ_URL/api/alerts/template" |
    jq --arg title "$1" --arg description "$2" --arg where "$3" --arg having "$4" --arg level "$5" '
      .Title = $title
      | .Description = $description
      | .OwnerId = null
      | .Where = $where
      | .Having = $having
      | .TimeGrouping = "00:01:00"
      | .NotificationLevel = $level' |
    curl -sf -X POST -H 'Content-Type: application/json' --data-binary @- "$SEQ_URL/api/alerts/" >/dev/null

  echo "Alert '$1' created."
}

create_alert "Order workflow failed" "Fires when an order workflow step fails." \
  "WorkflowStep is not null and @Level = 'Error'" "count > 0" "Error"

echo "Alerts: $SEQ_URL/#/alerts"
